IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF SCHEMA_ID(N'TEST') IS NULL EXEC(N'CREATE SCHEMA [TEST];');
GO

CREATE TABLE [TEST].[AcademicPrograms] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(150) NOT NULL,
    [Credits] int NOT NULL,
    [Status] int NOT NULL DEFAULT 1,
    [RegisteredBy] nvarchar(max) NULL,
    [Created] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModified] datetime2 NULL,
    CONSTRAINT [PK_AcademicPrograms] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [TEST].[Professors] (
    [Id] int NOT NULL IDENTITY,
    [ContractNumber] nvarchar(450) NOT NULL,
    [FirstName] nvarchar(100) NOT NULL,
    [SecondName] nvarchar(100) NULL,
    [FirstLastName] nvarchar(100) NOT NULL,
    [SecondLastName] nvarchar(100) NULL,
    [Status] int NOT NULL DEFAULT 1,
    [RegisteredBy] nvarchar(max) NULL,
    [Created] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModified] datetime2 NULL,
    CONSTRAINT [PK_Professors] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [TEST].[Students] (
    [Id] int NOT NULL IDENTITY,
    [FirstName] nvarchar(100) NOT NULL,
    [SecondName] nvarchar(100) NULL,
    [FirstLastName] nvarchar(100) NOT NULL,
    [SecondLastName] nvarchar(100) NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Email] nvarchar(120) NOT NULL,
    [Password] nvarchar(100) NOT NULL,
    [BirthDate] datetime2 NOT NULL,
    [Status] int NOT NULL DEFAULT 1,
    [ProgramId] int NOT NULL,
    [RegisteredBy] nvarchar(max) NULL,
    [Created] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModified] datetime2 NULL,
    CONSTRAINT [PK_Students] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Students_AcademicPrograms_ProgramId] FOREIGN KEY ([ProgramId]) REFERENCES [TEST].[AcademicPrograms] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [TEST].[Subjects] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(450) NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [Description] nvarchar(120) NULL,
    [Credits] int NOT NULL DEFAULT 3,
    [Status] int NOT NULL DEFAULT 1,
    [ProfessorId] int NOT NULL,
    [RegisteredBy] nvarchar(max) NULL,
    [Created] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModified] datetime2 NULL,
    CONSTRAINT [PK_Subjects] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Subjects_Professors_ProfessorId] FOREIGN KEY ([ProfessorId]) REFERENCES [TEST].[Professors] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [TEST].[StudentSubjects] (
    [Id] int NOT NULL IDENTITY,
    [Status] int NOT NULL DEFAULT 1,
    [StudentId] int NOT NULL,
    [SubjectId] int NOT NULL,
    [RegisteredBy] nvarchar(max) NULL,
    [Created] datetime2 NOT NULL,
    [LastModifiedBy] nvarchar(max) NULL,
    [LastModified] datetime2 NULL,
    CONSTRAINT [PK_StudentSubjects] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_StudentSubjects_Students_StudentId] FOREIGN KEY ([StudentId]) REFERENCES [TEST].[Students] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_StudentSubjects_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [TEST].[Subjects] ([Id]) ON DELETE NO ACTION
);
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Created', N'Credits', N'LastModified', N'LastModifiedBy', N'Name', N'RegisteredBy', N'Status') AND [object_id] = OBJECT_ID(N'[TEST].[AcademicPrograms]'))
    SET IDENTITY_INSERT [TEST].[AcademicPrograms] ON;
INSERT INTO [TEST].[AcademicPrograms] ([Id], [Created], [Credits], [LastModified], [LastModifiedBy], [Name], [RegisteredBy], [Status])
VALUES (1, '2026-11-04T00:00:00.0000000', 9, NULL, NULL, N'Sistemas', N'0214', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Created', N'Credits', N'LastModified', N'LastModifiedBy', N'Name', N'RegisteredBy', N'Status') AND [object_id] = OBJECT_ID(N'[TEST].[AcademicPrograms]'))
    SET IDENTITY_INSERT [TEST].[AcademicPrograms] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ContractNumber', N'Created', N'FirstLastName', N'FirstName', N'LastModified', N'LastModifiedBy', N'RegisteredBy', N'SecondLastName', N'SecondName', N'Status') AND [object_id] = OBJECT_ID(N'[TEST].[Professors]'))
    SET IDENTITY_INSERT [TEST].[Professors] ON;
INSERT INTO [TEST].[Professors] ([Id], [ContractNumber], [Created], [FirstLastName], [FirstName], [LastModified], [LastModifiedBy], [RegisteredBy], [SecondLastName], [SecondName], [Status])
VALUES (1, N'N001', '2026-11-04T00:00:00.0000000', N'Cuellar', N'Alexander', NULL, NULL, N'0214', NULL, NULL, 1),
(2, N'N002', '2026-11-04T00:00:00.0000000', N'Martinez', N'Pedro', NULL, NULL, N'0214', NULL, NULL, 1),
(3, N'N003', '2026-11-04T00:00:00.0000000', N'Lopez', N'Juan', NULL, NULL, N'0214', NULL, NULL, 1),
(4, N'N005', '2026-11-04T00:00:00.0000000', N'Perez', N'Camilo', NULL, NULL, N'0214', NULL, NULL, 1),
(5, N'N00177', '2026-11-04T00:00:00.0000000', N'Jimenez', N'Fernando', NULL, NULL, N'0214', NULL, NULL, 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ContractNumber', N'Created', N'FirstLastName', N'FirstName', N'LastModified', N'LastModifiedBy', N'RegisteredBy', N'SecondLastName', N'SecondName', N'Status') AND [object_id] = OBJECT_ID(N'[TEST].[Professors]'))
    SET IDENTITY_INSERT [TEST].[Professors] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'Created', N'Credits', N'Description', N'LastModified', N'LastModifiedBy', N'Name', N'ProfessorId', N'RegisteredBy', N'Status') AND [object_id] = OBJECT_ID(N'[TEST].[Subjects]'))
    SET IDENTITY_INSERT [TEST].[Subjects] ON;
INSERT INTO [TEST].[Subjects] ([Id], [Code], [Created], [Credits], [Description], [LastModified], [LastModifiedBy], [Name], [ProfessorId], [RegisteredBy], [Status])
VALUES (1, N'INGM0112', '2026-11-04T00:00:00.0000000', 3, NULL, NULL, NULL, N'Matemáticas discretas', 1, N'0214', 1),
(2, N'INGM0122', '2026-11-04T00:00:00.0000000', 3, NULL, NULL, NULL, N'Cálculo Integral', 1, N'0214', 1),
(3, N'INGM0132', '2026-11-04T00:00:00.0000000', 3, NULL, NULL, NULL, N'Álgebra lineal', 2, N'0214', 1),
(4, N'INGM0142', '2026-11-04T00:00:00.0000000', 3, NULL, NULL, NULL, N'Fisíca Matemática', 2, N'0214', 1),
(5, N'INGM0152', '2026-11-04T00:00:00.0000000', 3, NULL, NULL, NULL, N'Bases de datos', 3, N'0214', 1),
(6, N'INGM0162', '2026-11-04T00:00:00.0000000', 3, NULL, NULL, NULL, N'Estructura de Datos', 3, N'0214', 1),
(7, N'INGM01552', '2026-11-04T00:00:00.0000000', 3, NULL, NULL, NULL, N'Redes', 4, N'0214', 1),
(8, N'INGM01672', '2026-11-04T00:00:00.0000000', 3, NULL, NULL, NULL, N'Lógica I', 4, N'0214', 1),
(9, N'INGM0172', '2026-11-04T00:00:00.0000000', 3, NULL, NULL, NULL, N'Lógica II', 5, N'0214', 1),
(10, N'INGM0182', '2026-11-04T00:00:00.0000000', 3, NULL, NULL, NULL, N'Lógica III', 5, N'0214', 1);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'Created', N'Credits', N'Description', N'LastModified', N'LastModifiedBy', N'Name', N'ProfessorId', N'RegisteredBy', N'Status') AND [object_id] = OBJECT_ID(N'[TEST].[Subjects]'))
    SET IDENTITY_INSERT [TEST].[Subjects] OFF;
GO

CREATE UNIQUE INDEX [IX_Professors_ContractNumber] ON [TEST].[Professors] ([ContractNumber]);
GO

CREATE UNIQUE INDEX [IX_Students_Email] ON [TEST].[Students] ([Email]);
GO

CREATE INDEX [IX_Students_ProgramId] ON [TEST].[Students] ([ProgramId]);
GO

CREATE UNIQUE INDEX [IX_StudentSubjects_StudentId_SubjectId] ON [TEST].[StudentSubjects] ([StudentId], [SubjectId]);
GO

CREATE INDEX [IX_StudentSubjects_SubjectId] ON [TEST].[StudentSubjects] ([SubjectId]);
GO

CREATE UNIQUE INDEX [IX_Subjects_Code] ON [TEST].[Subjects] ([Code]);
GO

CREATE INDEX [IX_Subjects_ProfessorId] ON [TEST].[Subjects] ([ProfessorId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260411145612_FirstMigration', N'8.0.24');
GO

COMMIT;
GO

