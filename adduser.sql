USE DBResource;
GO

-- Полное обновление таблицы Users
BEGIN TRANSACTION;

-- Добавляем все недостающие колонки
IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
              WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'FailedLoginAttempts')
    ALTER TABLE Users ADD FailedLoginAttempts INT DEFAULT 0;

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
              WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'LastFailedLogin')
    ALTER TABLE Users ADD LastFailedLogin DATETIME NULL;

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
              WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'LockedUntil')
    ALTER TABLE Users ADD LockedUntil DATETIME NULL;

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
              WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'IsLocked')
    ALTER TABLE Users ADD IsLocked BIT DEFAULT 0;

IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
              WHERE TABLE_NAME = 'Users' AND COLUMN_NAME = 'LastLoginDate')
    ALTER TABLE Users ADD LastLoginDate DATETIME NULL;

-- Обновляем значения по умолчанию для существующих записей
UPDATE Users SET 
    FailedLoginAttempts = 0,
    IsLocked = 0
WHERE FailedLoginAttempts IS NULL OR IsLocked IS NULL;

COMMIT TRANSACTION;

PRINT 'Таблица Users успешно обновлена';