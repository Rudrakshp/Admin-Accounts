-- Fix the partially applied departmentinuser migration
-- This script will clean up the database so we can reapply the corrected migration

-- Step 1: Drop the index if it exists
IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Users_DepartmentId' AND object_id = OBJECT_ID('Users'))
BEGIN
    DROP INDEX [IX_Users_DepartmentId] ON [Users];
    PRINT 'Dropped index IX_Users_DepartmentId';
END
ELSE
BEGIN
    PRINT 'Index IX_Users_DepartmentId does not exist';
END
GO

-- Step 2: Drop the column if it exists
IF EXISTS (SELECT * FROM sys.columns WHERE name = 'DepartmentId' AND object_id = OBJECT_ID('Users'))
BEGIN
    ALTER TABLE [Users] DROP COLUMN [DepartmentId];
    PRINT 'Dropped column DepartmentId from Users table';
END
ELSE
BEGIN
    PRINT 'Column DepartmentId does not exist in Users table';
END
GO

-- Step 3: Remove the migration history entry if it exists
IF EXISTS (SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = '20251126105104_departmentinuser')
BEGIN
    DELETE FROM [__EFMigrationsHistory] WHERE [MigrationId] = '20251126105104_departmentinuser';
    PRINT 'Removed migration history entry for departmentinuser';
END
ELSE
BEGIN
    PRINT 'Migration history entry for departmentinuser does not exist';
END
GO

PRINT 'Database cleanup completed. You can now run: update-database';
