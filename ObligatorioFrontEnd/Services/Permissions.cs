using ObligatorioFrontEnd.Models;

namespace ObligatorioFrontEnd.Services;

public enum SigaModule
{
    Empresas,
    Establecimientos,
    Potreros,
    Campanas,
    Eventos,
    Tareas,
    Historial,
    Catalogos,
    Reportes,
    Usuarios,
    Auditoria,
    Insumos,
    Maquinaria
}

/// <summary>
/// Matriz de permisos de la sección 4.1 del documento v2. La interfaz usa estos
/// métodos para ocultar opciones, pero cada servicio vuelve a validar la operación.
/// </summary>
public static class Permissions
{
    public static bool CanView(UserRole role, SigaModule module) =>
        TieneAccesoWeb(role) && module switch
        {
            SigaModule.Empresas => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa,
            SigaModule.Usuarios => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa,
            SigaModule.Establecimientos => true,
            SigaModule.Potreros => true,
            SigaModule.Campanas => true,
            SigaModule.Eventos => true,
            SigaModule.Tareas => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa,
            SigaModule.Historial => true,
            SigaModule.Catalogos => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa or UserRole.IngenieroAgronomo,
            SigaModule.Reportes => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa or UserRole.IngenieroAgronomo,
            SigaModule.Auditoria => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa,
            SigaModule.Insumos => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa or UserRole.IngenieroAgronomo,
            SigaModule.Maquinaria => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa or UserRole.IngenieroAgronomo,
            _ => false
        };

    public static bool CanManage(UserRole role, SigaModule module) =>
        TieneAccesoWeb(role) && module switch
        {
            SigaModule.Empresas => role == UserRole.AdministradorGeneral,
            SigaModule.Usuarios => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa,
            SigaModule.Establecimientos => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa,
            SigaModule.Potreros => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa,
            SigaModule.Campanas => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa or UserRole.IngenieroAgronomo,
            SigaModule.Eventos => role == UserRole.IngenieroAgronomo,
            SigaModule.Tareas => CanCreateTarea(role),
            SigaModule.Catalogos => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa,
            SigaModule.Insumos => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa,
            SigaModule.Maquinaria => role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa,
            _ => false
        };

    /// <summary>
    /// Operario de Campo y Contratista se administran como usuarios, pero su
    /// operación diaria vive en la app móvil: no acceden a ningún módulo web.
    /// </summary>
    private static bool TieneAccesoWeb(UserRole role) =>
        role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa or UserRole.IngenieroAgronomo;

    public static bool CanManageCultivos(UserRole role) =>
        role is UserRole.AdministradorGeneral or UserRole.AdministradorEmpresa or UserRole.IngenieroAgronomo;

    public static bool CanCreateTarea(UserRole role) => role == UserRole.IngenieroAgronomo;

    public static bool CanAssignTarea(UserRole role) =>
        role is UserRole.AdministradorEmpresa or UserRole.IngenieroAgronomo;

    public static bool CanExecuteTarea(UserRole role) =>
        role is UserRole.OperarioCampo or UserRole.Contratista;

    public static bool CanVerifyTarea(UserRole role) =>
        role is UserRole.AdministradorEmpresa or UserRole.IngenieroAgronomo;

    public static bool CanAnularTarea(UserRole role) =>
        role is UserRole.AdministradorEmpresa or UserRole.IngenieroAgronomo;

    public static bool CanHidePhoto(UserRole role) =>
        role is UserRole.AdministradorEmpresa or UserRole.IngenieroAgronomo;
}
