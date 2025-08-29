-- 1. Процедура для получения списка сотрудников с фильтрацией и сортировкой
CREATE PROCEDURE dbo.GetEmployees
    @StatusFilter INT = NULL,
    @DepartmentFilter INT = NULL,
    @PostFilter INT = NULL,
    @LastNameFilter VARCHAR(100) = NULL,
    @SortField VARCHAR(50) = 'last_name',
    @SortDirection VARCHAR(4) = 'ASC'
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @SQL NVARCHAR(MAX);
    
    SET @SQL = N'
    SELECT 
        p.id,
        p.last_name + '' '' + LEFT(p.first_name, 1) + ''. '' + LEFT(p.second_name, 1) + ''.'' AS FullName,
        s.name AS StatusName,
        d.name AS DepartmentName,
        po.name AS PostName,
        p.date_employ,
        p.date_uneploy
    FROM dbo.persons p
    INNER JOIN dbo.status s ON p.status = s.id
    INNER JOIN dbo.deps d ON p.id_dep = d.id
    INNER JOIN dbo.posts po ON p.id_post = po.id
    WHERE 1 = 1'
    
    IF @StatusFilter IS NOT NULL
        SET @SQL = @SQL + N' AND p.status = @StatusFilter'
    
    IF @DepartmentFilter IS NOT NULL
        SET @SQL = @SQL + N' AND p.id_dep = @DepartmentFilter'
    
    IF @PostFilter IS NOT NULL
        SET @SQL = @SQL + N' AND p.id_post = @PostFilter'
    
    IF @LastNameFilter IS NOT NULL
        SET @SQL = @SQL + N' AND p.last_name LIKE ''%'' + @LastNameFilter + ''%'''
    
    SET @SQL = @SQL + N' ORDER BY ' + QUOTENAME(@SortField) + ' ' + @SortDirection
    
    EXEC sp_executesql @SQL, 
        N'@StatusFilter INT, @DepartmentFilter INT, @PostFilter INT, @LastNameFilter VARCHAR(100)',
        @StatusFilter, @DepartmentFilter, @PostFilter, @LastNameFilter
END
GO

-- 2. Процедура для получения справочника статусов
CREATE PROCEDURE dbo.GetStatuses
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, name FROM dbo.status ORDER BY name
END
GO

-- 3. Процедура для получения справочника отделов
CREATE PROCEDURE dbo.GetDepartments
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, name FROM dbo.deps ORDER BY name
END
GO

-- 4. Процедура для получения справочника должностей
CREATE PROCEDURE dbo.GetPosts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id, name FROM dbo.posts ORDER BY name
END
GO

-- 5. Процедура для получения статистики по принятым сотрудникам
CREATE PROCEDURE dbo.GetHiredStatistics
    @StatusId INT = NULL,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CONVERT(DATE, p.date_employ) AS StatDate,
        COUNT(*) AS EmployeeCount
    FROM dbo.persons p
    WHERE p.date_employ BETWEEN @StartDate AND @EndDate
        AND (@StatusId IS NULL OR p.status = @StatusId)
    GROUP BY CONVERT(DATE, p.date_employ)
    ORDER BY StatDate
END
GO

-- 6. Процедура для получения статистики по уволенным сотрудникам
CREATE PROCEDURE dbo.GetFiredStatistics
    @StatusId INT = NULL,
    @StartDate DATETIME,
    @EndDate DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CONVERT(DATE, p.date_uneploy) AS StatDate,
        COUNT(*) AS EmployeeCount
    FROM dbo.persons p
    WHERE p.date_uneploy BETWEEN @StartDate AND @EndDate
        AND (@StatusId IS NULL OR p.status = @StatusId)
        AND p.date_uneploy IS NOT NULL
    GROUP BY CONVERT(DATE, p.date_uneploy)
    ORDER BY StatDate
END
GO

-- 7. Процедура для проверки существования статуса
CREATE PROCEDURE dbo.CheckStatusExists
    @StatusId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.status WHERE id = @StatusId) THEN 1 ELSE 0 END AS [Exists]
END
GO

-- 8. Процедура для проверки существования отдела
CREATE PROCEDURE dbo.CheckDepartmentExists
    @DepartmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.deps WHERE id = @DepartmentId) THEN 1 ELSE 0 END AS [Exists]
END
GO

-- 9. Процедура для проверки существования должности
CREATE PROCEDURE dbo.CheckPostExists
    @PostId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.posts WHERE id = @PostId) THEN 1 ELSE 0 END AS [Exists]
END
GO