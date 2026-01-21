USE [GestionAdopcionMascotas]
GO

DECLARE @IdRolAdmin INT = (SELECT idRol FROM Rol WHERE nombre = 'Administrador');

IF NOT EXISTS (SELECT 1 FROM Menu WHERE Url = N'~/Presentacion/Mantenimiento/RolMantenimiento.aspx')
BEGIN
    INSERT INTO Menu (Nombre, Url, Icono, Orden, Activo, Descripcion, IdMenuPadre)
    VALUES (N'Roles', N'~/Presentacion/Mantenimiento/RolMantenimiento.aspx', N'bi bi-person-badge', 10, 1, N'Mantenimiento de roles', NULL);
END

IF NOT EXISTS (SELECT 1 FROM Menu WHERE Url = N'~/Presentacion/Mantenimiento/MenuMantenimiento.aspx')
BEGIN
    INSERT INTO Menu (Nombre, Url, Icono, Orden, Activo, Descripcion, IdMenuPadre)
    VALUES (N'Menús', N'~/Presentacion/Mantenimiento/MenuMantenimiento.aspx', N'bi bi-menu-button-wide', 20, 1, N'Mantenimiento de menús', NULL);
END

IF NOT EXISTS (SELECT 1 FROM Menu WHERE Url = N'~/Presentacion/Mantenimiento/RolMenuMantenimiento.aspx')
BEGIN
    INSERT INTO Menu (Nombre, Url, Icono, Orden, Activo, Descripcion, IdMenuPadre)
    VALUES (N'Rol - Menú', N'~/Presentacion/Mantenimiento/RolMenuMantenimiento.aspx', N'bi bi-link-45deg', 30, 1, N'Asignación de menús por rol', NULL);
END

IF NOT EXISTS (SELECT 1 FROM Menu WHERE Url = N'~/Presentacion/Mantenimiento/UsuarioRolMantenimiento.aspx')
BEGIN
    INSERT INTO Menu (Nombre, Url, Icono, Orden, Activo, Descripcion, IdMenuPadre)
    VALUES (N'Usuario - Rol', N'~/Presentacion/Mantenimiento/UsuarioRolMantenimiento.aspx', N'bi bi-people', 40, 1, N'Asignación de roles por usuario', NULL);
END

IF @IdRolAdmin IS NOT NULL
BEGIN
    DECLARE @IdMenuRol INT = (SELECT IdMenu FROM Menu WHERE Url = N'~/Presentacion/Mantenimiento/RolMantenimiento.aspx');
    DECLARE @IdMenuMenu INT = (SELECT IdMenu FROM Menu WHERE Url = N'~/Presentacion/Mantenimiento/MenuMantenimiento.aspx');
    DECLARE @IdMenuRolMenu INT = (SELECT IdMenu FROM Menu WHERE Url = N'~/Presentacion/Mantenimiento/RolMenuMantenimiento.aspx');
    DECLARE @IdMenuUsuarioRol INT = (SELECT IdMenu FROM Menu WHERE Url = N'~/Presentacion/Mantenimiento/UsuarioRolMantenimiento.aspx');

    IF @IdMenuRol IS NOT NULL AND NOT EXISTS (SELECT 1 FROM RolMenu WHERE IdRol = @IdRolAdmin AND IdMenu = @IdMenuRol)
        INSERT INTO RolMenu (IdRol, IdMenu) VALUES (@IdRolAdmin, @IdMenuRol);

    IF @IdMenuMenu IS NOT NULL AND NOT EXISTS (SELECT 1 FROM RolMenu WHERE IdRol = @IdRolAdmin AND IdMenu = @IdMenuMenu)
        INSERT INTO RolMenu (IdRol, IdMenu) VALUES (@IdRolAdmin, @IdMenuMenu);

    IF @IdMenuRolMenu IS NOT NULL AND NOT EXISTS (SELECT 1 FROM RolMenu WHERE IdRol = @IdRolAdmin AND IdMenu = @IdMenuRolMenu)
        INSERT INTO RolMenu (IdRol, IdMenu) VALUES (@IdRolAdmin, @IdMenuRolMenu);

    IF @IdMenuUsuarioRol IS NOT NULL AND NOT EXISTS (SELECT 1 FROM RolMenu WHERE IdRol = @IdRolAdmin AND IdMenu = @IdMenuUsuarioRol)
        INSERT INTO RolMenu (IdRol, IdMenu) VALUES (@IdRolAdmin, @IdMenuUsuarioRol);
END
GO
