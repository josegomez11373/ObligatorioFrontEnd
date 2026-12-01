// Interop mínimo con Leaflet para el mapa de ubicación de un evento.
// Se carga bajo demanda para no descargar la librería hasta que haga falta.

const mapas = new Map();

let cargaLeaflet = null;

function leaflet() {
    return window.L ?? null;
}

function cargarLeaflet() {
    if (leaflet()) {
        return Promise.resolve(window.L);
    }

    if (cargaLeaflet) {
        return cargaLeaflet;
    }

    cargaLeaflet = new Promise((resolve, reject) => {
        const script = document.createElement('script');
        script.src = '/lib/leaflet/leaflet.js';
        script.async = true;
        script.onload = () => leaflet()
            ? resolve(window.L)
            : reject(new Error('Leaflet no se inicializó.'));
        script.onerror = () => reject(new Error('No se pudo cargar Leaflet.'));
        document.head.appendChild(script);
    });

    return cargaLeaflet;
}

function crearIcono(L) {
    return L.divIcon({
        className: 'mapa-pin mapa-pin--seleccion',
        html: '<span></span>',
        iconSize: [26, 26],
        iconAnchor: [13, 13]
    });
}

function agregarTiles(mapa, referencia) {
    const L = leaflet();
    let avisado = false;

    const tiles = L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>',
        maxZoom: 19
    }).addTo(mapa);

    tiles.on('tileerror', () => {
        if (avisado || !referencia) {
            return;
        }

        avisado = true;
        referencia.invokeMethodAsync('OnTilesError');
    });
}

// Crea el mapa y devuelve false si Leaflet no pudo cargarse.
export async function crear(id, latitud, longitud, conPin, editable, referencia) {
    try {
        await cargarLeaflet();
    } catch {
        return false;
    }

    const L = leaflet();
    const contenedor = document.getElementById(id);
    if (!L || !contenedor) {
        return false;
    }

    destruir(id);

    const mapa = L.map(contenedor, { zoomControl: true, scrollWheelZoom: false })
        .setView([latitud, longitud], 13);

    agregarTiles(mapa, referencia);
    L.control.scale({ imperial: false }).addTo(mapa);

    const entrada = { mapa, marcador: null, editable, referencia };

    entrada.avisar = (posicion) => {
        if (referencia) {
            referencia.invokeMethodAsync('OnPinMovido', posicion.lat, posicion.lng);
        }
    };

    entrada.colocar = (posicion, notificar) => {
        if (!entrada.marcador) {
            entrada.marcador = L.marker(posicion, {
                draggable: editable,
                icon: crearIcono(L),
                title: 'Ubicación del evento'
            }).addTo(mapa);

            if (editable) {
                entrada.marcador.on('dragend', () => entrada.avisar(entrada.marcador.getLatLng()));
            }
        } else {
            entrada.marcador.setLatLng(posicion);
        }

        if (notificar) {
            entrada.avisar(entrada.marcador.getLatLng());
        }
    };

    if (editable) {
        mapa.on('click', (evento) => entrada.colocar(evento.latlng, true));
    }

    if (conPin) {
        entrada.colocar(L.latLng(latitud, longitud), false);
    }

    mapas.set(id, entrada);

    // El mapa vive dentro de un panel que puede animarse al abrirse.
    requestAnimationFrame(() => invalidar(mapa));
    setTimeout(() => invalidar(mapa), 250);

    return true;
}

export function fijarPin(id, latitud, longitud) {
    const entrada = mapas.get(id);
    if (!entrada || !entrada.colocar) {
        return;
    }

    const posicion = [latitud, longitud];
    entrada.colocar(posicion, false);
    entrada.mapa.panTo(posicion, { animate: false });
}

export function quitarPin(id) {
    const entrada = mapas.get(id);
    if (!entrada || !entrada.marcador) {
        return;
    }

    entrada.mapa.removeLayer(entrada.marcador);
    entrada.marcador = null;
}

export function destruir(id) {
    const entrada = mapas.get(id);
    if (!entrada) {
        return;
    }

    mapas.delete(id);

    try {
        entrada.mapa.stop();
        entrada.mapa.off();
        entrada.mapa.remove();
    } catch {
        // El contenedor pudo desaparecer durante la navegación.
    }
}

function invalidar(mapa) {
    try {
        mapa.invalidateSize();
    } catch {
        // El mapa ya no existe.
    }
}
