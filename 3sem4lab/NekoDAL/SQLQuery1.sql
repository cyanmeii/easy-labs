/*
Скрипт развертывания для C:\USERS\ADMIN\SOURCE\REPOS\NEKOTALIAREMAKE-3F95B82C482CA3850F8796A973412C96E12A71A4\NEKODAL\NEKOTALIADATABASE.MDF

Этот код создан инструментом.
Изменения в этом файле могут привести к неправильной работе и будут утрачены при
повторном создании кода.
*/

GO
SET ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL, QUOTED_IDENTIFIER ON;

SET NUMERIC_ROUNDABORT OFF;


GO
:setvar DatabaseName "C:\USERS\ADMIN\SOURCE\REPOS\NEKOTALIAREMAKE-3F95B82C482CA3850F8796A973412C96E12A71A4\NEKODAL\NEKOTALIADATABASE.MDF"
:setvar DefaultFilePrefix "C_\USERS\ADMIN\SOURCE\REPOS\NEKOTALIAREMAKE-3F95B82C482CA3850F8796A973412C96E12A71A4\NEKODAL\NEKOTALIADATABASE.MDF_"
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
PRINT N'Обновление завершено.';


GO
