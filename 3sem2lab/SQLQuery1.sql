/*
Скрипт развертывания для C:\USERS\ADMIN\SOURCE\REPOS\NEKOTALIAREMAKE_WINFORMS\NEKODAL\DISHDATABASE.MDF

Этот код создан инструментом.
Изменения в этом файле могут привести к неправильной работе и будут утрачены при
повторном создании кода.
*/

GO
SET ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL, QUOTED_IDENTIFIER ON;

SET NUMERIC_ROUNDABORT OFF;


GO
:setvar DatabaseName "C:\USERS\ADMIN\SOURCE\REPOS\NEKOTALIAREMAKE_WINFORMS\NEKODAL\DISHDATABASE.MDF"
:setvar DefaultFilePrefix "C_\USERS\ADMIN\SOURCE\REPOS\NEKOTALIAREMAKE_WINFORMS\NEKODAL\DISHDATABASE.MDF_"
:setvar DefaultDataPath "C:\Users\admin\AppData\Local\Microsoft\Microsoft SQL Server Local DB\Instances\MSSQLLocalDB\"
:setvar DefaultLogPath "C:\Users\admin\AppData\Local\Microsoft\Microsoft SQL Server Local DB\Instances\MSSQLLocalDB\"

GO
:on error exit
GO
/*
Обнаружить режим SQLCMD и отключить выполнение сценария, если режим SQLCMD не поддерживается.
Чтобы снова включить сценарий после включения режима SQLCMD, выполните следующую команду:
SET NOEXEC OFF; 
*/
:setvar __IsSqlCmdEnabled "True"
GO
IF N'$(__IsSqlCmdEnabled)' NOT LIKE N'True'
    BEGIN
        PRINT N'Для успешного выполнения этого скрипта должен быть включен режим SQLCMD.';
        SET NOEXEC ON;
    END


GO
USE [$(DatabaseName)];


GO

IF (SELECT OBJECT_ID('tempdb..#tmpErrors')) IS NOT NULL DROP TABLE #tmpErrors
GO
CREATE TABLE #tmpErrors (Error int)
GO
SET XACT_ABORT ON
GO
SET TRANSACTION ISOLATION LEVEL READ COMMITTED
GO
BEGIN TRANSACTION
GO
PRINT N'Идет создание Таблица [dbo].[Dishes]…';


GO
CREATE TABLE [dbo].[Dishes] (
    [ID]               INT             IDENTITY (1, 1) NOT NULL,
    [Name]             NVARCHAR (255)  NOT NULL,
    [Price]            DECIMAL (10, 2) NOT NULL,
    [Ingredients]      NVARCHAR (MAX)  NOT NULL,
    [TimeForPreparing] INT             NOT NULL,
    [Calories]         INT             NOT NULL,
    [Cuisine]          INT             NOT NULL,
    PRIMARY KEY CLUSTERED ([ID] ASC)
);


GO
IF @@ERROR <> 0
   AND @@TRANCOUNT > 0
    BEGIN
        ROLLBACK;
    END

IF OBJECT_ID(N'tempdb..#tmpErrors') IS NULL
    CREATE TABLE [#tmpErrors] (
        Error INT
    );

IF @@TRANCOUNT = 0
    BEGIN
        INSERT  INTO #tmpErrors (Error)
        VALUES                 (1);
        BEGIN TRANSACTION;
    END


GO

IF EXISTS (SELECT * FROM #tmpErrors) ROLLBACK TRANSACTION
GO
IF @@TRANCOUNT>0 BEGIN
PRINT N'Транзакции обновления базы данных успешно завершены.'
COMMIT TRANSACTION
END
ELSE PRINT N'Сбой транзакций обновления базы данных.'
GO
IF (SELECT OBJECT_ID('tempdb..#tmpErrors')) IS NOT NULL DROP TABLE #tmpErrors
GO
GO
PRINT N'Обновление завершено.';


GO
