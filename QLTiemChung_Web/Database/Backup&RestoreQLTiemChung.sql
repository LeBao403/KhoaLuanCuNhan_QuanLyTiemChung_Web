-----------------------------------------------------
-- PHẦN 1.1: CHUYỂN DB SANG CHẾ ĐỘ FULL
-----------------------------------------------------
ALTER DATABASE QL_TiemChung
SET RECOVERY FULL;
GO

-----------------------------------------------------
-- PHẦN 1.2: BACKUP FULL
-----------------------------------------------------
BACKUP DATABASE QL_TiemChung
TO DISK = 'D:\Backups\QL_TiemChung_FULL.bak'
WITH INIT, DESCRIPTION = 'FULL BACKUP DB QL_TiemChung';
GO

-----------------------------------------------------
-- PHẦN 1.3: BACKUP DIFFERENTIAL
-----------------------------------------------------
BACKUP DATABASE QL_TiemChung
TO DISK = 'D:\Backups\QL_TiemChung_DIFF.bak'
WITH DIFFERENTIAL,
     DESCRIPTION = 'DIFFERENTIAL BACKUP DB QL_TiemChung';
GO

-----------------------------------------------------
-- PHẦN 1.4: BACKUP LOG
-----------------------------------------------------
BACKUP LOG QL_TiemChung
TO DISK = 'D:\Backups\QL_TiemChung_LOG.trn'
WITH DESCRIPTION = 'LOG BACKUP DB QL_TiemChung';
GO

-----------------------------------------------------
-- PHẦN 1.5: PHỤC HỒI NHIỀU BƯỚC (MINH HỌA)
-- CHỈ CHẠY KHI BẠN MUỐN THỰC SỰ RESTORE DB
-----------------------------------------------------

-- B1: BACKUP TAIL OF THE LOG (nếu DB còn đang hoạt động)
BACKUP LOG QL_TiemChung
TO DISK = 'D:\Backups\QL_TiemChung_TAILLOG.trn'
WITH NORECOVERY;
GO

-- B2: RESTORE FULL BACKUP
RESTORE DATABASE QL_TiemChung
FROM DISK = 'D:\Backups\QL_TiemChung_FULL.bak'
WITH NORECOVERY, REPLACE;
GO

-- B3: RESTORE DIFFERENTIAL BACKUP
RESTORE DATABASE QL_TiemChung
FROM DISK = 'D:\Backups\QL_TiemChung_DIFF.bak'
WITH NORECOVERY;
GO

-- B4: RESTORE LOG BACKUP
RESTORE LOG QL_TiemChung
FROM DISK = 'D:\Backups\QL_TiemChung_LOG.trn'
WITH NORECOVERY;
GO

-- B5: RESTORE TAIL LOG
RESTORE LOG QL_TiemChung
FROM DISK = 'D:\Backups\QL_TiemChung_TAILLOG.trn'
WITH RECOVERY;
GO

-----------------------------------------------------
-- PHẦN 2: TẠO CÁC STORED PROCEDURE BACKUP
-----------------------------------------------------
USE QL_TiemChung;
GO

-- PROC Full Backup
IF OBJECT_ID('dbo.BackupFull_QLTiemChung', 'P') IS NOT NULL
    DROP PROCEDURE dbo.BackupFull_QLTiemChung;
GO

CREATE PROCEDURE dbo.BackupFull_QLTiemChung
AS
BEGIN
    SET NOCOUNT ON;

    BACKUP DATABASE QL_TiemChung
    TO DISK = 'D:\Backups\QL_TiemChung_FULL.bak'
    WITH INIT, DESCRIPTION = 'Weekly Full Backup - QL_TiemChung';
END
GO

-- PROC Differential Backup
IF OBJECT_ID('dbo.BackupDifferential_QLTiemChung', 'P') IS NOT NULL
    DROP PROCEDURE dbo.BackupDifferential_QLTiemChung;
GO

CREATE PROCEDURE dbo.BackupDifferential_QLTiemChung
AS
BEGIN
    SET NOCOUNT ON;

    BACKUP DATABASE QL_TiemChung
    TO DISK = 'D:\Backups\QL_TiemChung_DIFF.bak'
    WITH DIFFERENTIAL, INIT,
         DESCRIPTION = 'Differential Backup - QL_TiemChung';
END
GO

-- PROC Log Backup
IF OBJECT_ID('dbo.BackupLog_QLTiemChung', 'P') IS NOT NULL
    DROP PROCEDURE dbo.BackupLog_QLTiemChung;
GO

CREATE PROCEDURE dbo.BackupLog_QLTiemChung
AS
BEGIN
    SET NOCOUNT ON;

    BACKUP LOG QL_TiemChung
    TO DISK = 'D:\Backups\QL_TiemChung_LOG.trn'
    WITH INIT,
         DESCRIPTION = 'Daily Log Backup - QL_TiemChung';
END
GO
---test
USE QL_TiemChung;
GO
EXEC dbo.BackupFull_QLTiemChung;

-----------------------------------------------------
-- PHẦN 3: TẠO CÁC STORED PROCEDURE RESTORE
----------------------------------------------------
USE master;
GO

IF OBJECT_ID('dbo.RestoreFull_QLTiemChung', 'P') IS NOT NULL
    DROP PROCEDURE dbo.RestoreFull_QLTiemChung;
GO

CREATE PROCEDURE dbo.RestoreFull_QLTiemChung
AS
BEGIN
    SET NOCOUNT ON;

    -- CHUYỂN SANG SINGLE_USER ĐỂ RESTORE
    ALTER DATABASE QL_TiemChung 
    SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

    RESTORE DATABASE QL_TiemChung
    FROM DISK = 'D:\Backups\QL_TiemChung_FULL.bak'
    WITH REPLACE;

    ALTER DATABASE QL_TiemChung 
    SET MULTI_USER;
END
GO
--test
USE master;
GO
EXEC dbo.RestoreFull_QLTiemChung;

-----------------------------------------------------
-- PHẦN 3.1: JOB CHO FULL BACKUP
-----------------------------------------------------
USE msdb;
GO

EXEC sp_add_job
    @job_name = N'QLTC_Full_Backup_Job';

EXEC sp_add_jobstep
    @job_name = N'QLTC_Full_Backup_Job',
    @step_name = N'Execute Full Backup',
    @subsystem = N'TSQL',
    @command = N'EXEC BackupFull_QLTiemChung',
    @database_name = N'master';

-- Lịch: 23h Thứ Hai & Thứ Năm (2 + 32 = 34)
EXEC sp_add_jobschedule
    @job_name = N'QLTC_Full_Backup_Job',
    @name = N'Full Backup Schedule',
    @freq_type = 4,             -- Weekly
    @freq_interval = 34,        -- Mon (2) + Thu (32)
    @active_start_time = 230000; -- 23:00
GO

EXEC sp_add_jobserver
    @job_name = N'QLTC_Full_Backup_Job';
GO

-----------------------------------------------------
-- PHẦN 3.2: JOB CHO DIFFERENTIAL BACKUP
-----------------------------------------------------
USE msdb;
GO

EXEC sp_add_job
    @job_name = N'QLTC_Diff_Backup_Job';

EXEC sp_add_jobstep
    @job_name = N'QLTC_Diff_Backup_Job',
    @step_name = N'Execute Differential Backup',
    @subsystem = N'TSQL',
    @command = N'EXEC BackupDifferential_QLTiemChung',
    @database_name = N'master';

-- Lịch: 23h các ngày Tue, Wed, Fri, Sat, Sun
-- 4 + 8 + 16 + 64 + 128 = 220
EXEC sp_add_jobschedule
    @job_name = N'QLTC_Diff_Backup_Job',
    @name = N'Differential Backup Schedule',
    @freq_type = 4,              -- Weekly
    @freq_interval = 220,
    @active_start_time = 230000; -- 23:00
GO

EXEC sp_add_jobserver
    @job_name = N'QLTC_Diff_Backup_Job';
GO

-----------------------------------------------------
-- PHẦN 3.3: JOB CHO LOG BACKUP
-----------------------------------------------------
USE msdb;
GO

EXEC sp_add_job
    @job_name = N'QLTC_Log_Backup_Job';

EXEC sp_add_jobstep
    @job_name = N'QLTC_Log_Backup_Job',
    @step_name = N'Execute Log Backup',
    @subsystem = N'TSQL',
    @command = N'EXEC BackupLog_QLTiemChung',
    @database_name = N'master';

-- Lịch: 12h trưa mỗi ngày
EXEC sp_add_jobschedule
    @job_name = N'QLTC_Log_Backup_Job',
    @name = N'Log Backup Schedule',
    @freq_type = 4,              -- Weekly
    @freq_interval = 127,        -- 1+2+4+8+16+32+64 (tất cả các ngày)
    @active_start_time = 120000; -- 12:00
GO

EXEC sp_add_jobserver
    @job_name = N'QLTC_Log_Backup_Job';
GO

-----------------------------------------------------
-- PHẦN 3.4: KIỂM TRA JOB VÀ LỊCH
-----------------------------------------------------
-- Danh sách các job
SELECT job_id, name
FROM msdb.dbo.sysjobs;

-- Lịch trình của các job
SELECT schedule_id, name, freq_type, freq_interval, active_start_time
FROM msdb.dbo.sysschedules;
GO
