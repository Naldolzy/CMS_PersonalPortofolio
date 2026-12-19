IF DB_ID(N'CMS_PersonalPortofolio') IS NULL
	CREATE DATABASE CMS_PersonalPortofolio;
GO

USE CMS_PersonalPortofolio;
GO

IF OBJECT_ID(N'dbo.users', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.users (
		id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_users PRIMARY KEY,
		name nvarchar(100) NOT NULL,
		email varchar(100) NOT NULL,
		password varchar(255) NOT NULL,
		role varchar(20) NOT NULL CONSTRAINT DF_users_role DEFAULT ('admin'),
		is_active bit NOT NULL CONSTRAINT DF_users_is_active DEFAULT (1),
		created_at datetime NOT NULL CONSTRAINT DF_users_created_at DEFAULT (GETDATE()),
		updated_at datetime NULL,
		CONSTRAINT CK_users_role CHECK (role IN ('admin', 'editor')),
		CONSTRAINT UQ_users_email UNIQUE (email)
	);
END;
GO

IF COL_LENGTH(N'dbo.users', N'role') IS NULL
	ALTER TABLE dbo.users ADD role varchar(20) NOT NULL CONSTRAINT DF_users_role_upgrade DEFAULT ('admin') WITH VALUES;
IF COL_LENGTH(N'dbo.users', N'is_active') IS NULL
	ALTER TABLE dbo.users ADD is_active bit NOT NULL CONSTRAINT DF_users_is_active_upgrade DEFAULT (1) WITH VALUES;
IF COL_LENGTH(N'dbo.users', N'updated_at') IS NULL
	ALTER TABLE dbo.users ADD updated_at datetime NULL;
UPDATE dbo.users SET created_at = GETDATE() WHERE created_at IS NULL;
ALTER TABLE dbo.users ALTER COLUMN name nvarchar(100) NOT NULL;
ALTER TABLE dbo.users ALTER COLUMN email varchar(100) NOT NULL;
ALTER TABLE dbo.users ALTER COLUMN password varchar(255) NOT NULL;
ALTER TABLE dbo.users ALTER COLUMN created_at datetime NOT NULL;
IF NOT EXISTS (
    SELECT 1 FROM sys.default_constraints AS dc
    INNER JOIN sys.columns AS c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.users') AND c.name = N'created_at')
    ALTER TABLE dbo.users ADD CONSTRAINT DF_users_created_at_upgrade DEFAULT (GETDATE()) FOR created_at;
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_users_role' AND parent_object_id = OBJECT_ID(N'dbo.users'))
	ALTER TABLE dbo.users ADD CONSTRAINT CK_users_role CHECK (role IN ('admin', 'editor'));
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_users_email' AND object_id = OBJECT_ID(N'dbo.users'))
	CREATE UNIQUE INDEX UQ_users_email ON dbo.users(email);
GO

IF OBJECT_ID(N'dbo.categories', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.categories (
		id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_categories PRIMARY KEY,
		name nvarchar(100) NOT NULL,
		slug varchar(120) NOT NULL,
		description nvarchar(255) NULL,
		created_at datetime NOT NULL CONSTRAINT DF_categories_created_at DEFAULT (GETDATE()),
		updated_at datetime NULL,
		CONSTRAINT UQ_categories_slug UNIQUE (slug)
	);
END;
IF COL_LENGTH(N'dbo.categories', N'slug') IS NULL
	ALTER TABLE dbo.categories ADD slug varchar(120) NULL;
IF COL_LENGTH(N'dbo.categories', N'description') IS NULL
	ALTER TABLE dbo.categories ADD description nvarchar(255) NULL;
GO
UPDATE dbo.categories
SET slug = LEFT(LOWER(REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(name)), N' ', '-'), N'&', 'dan'), N'/', '-')) + '-' + CONVERT(varchar(20), id), 120)
WHERE slug IS NULL OR LTRIM(RTRIM(slug)) = '';
UPDATE dbo.categories SET created_at = GETDATE() WHERE created_at IS NULL;
ALTER TABLE dbo.categories ALTER COLUMN name nvarchar(100) NOT NULL;
ALTER TABLE dbo.categories ALTER COLUMN slug varchar(120) NOT NULL;
ALTER TABLE dbo.categories ALTER COLUMN created_at datetime NOT NULL;
IF NOT EXISTS (
    SELECT 1 FROM sys.default_constraints AS dc
    INNER JOIN sys.columns AS c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.categories') AND c.name = N'created_at')
    ALTER TABLE dbo.categories ADD CONSTRAINT DF_categories_created_at_upgrade DEFAULT (GETDATE()) FOR created_at;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_categories_slug' AND object_id = OBJECT_ID(N'dbo.categories'))
	CREATE UNIQUE INDEX UQ_categories_slug ON dbo.categories(slug);
GO

IF OBJECT_ID(N'dbo.media', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.media (
		id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_media PRIMARY KEY,
		user_id bigint NOT NULL,
		file_name varchar(255) NOT NULL,
		file_path varchar(255) NOT NULL,
		file_type varchar(100) NULL,
		file_size bigint NULL,
		alt_text nvarchar(150) NULL,
		created_at datetime NOT NULL CONSTRAINT DF_media_created_at DEFAULT (GETDATE()),
		updated_at datetime NULL,
		CONSTRAINT FK_media_users FOREIGN KEY (user_id) REFERENCES dbo.users(id)
	);
END;
GO

IF OBJECT_ID(N'dbo.settings', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.settings (
		id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_settings PRIMARY KEY,
		site_name nvarchar(150) NOT NULL,
		tagline nvarchar(200) NULL,
		logo_media_id bigint NULL,
		contact_email varchar(100) NULL,
		contact_phone varchar(30) NULL,
		address nvarchar(255) NULL,
		footer_text nvarchar(200) NULL,
		created_at datetime NOT NULL CONSTRAINT DF_settings_created_at DEFAULT (GETDATE()),
		updated_at datetime NULL,
		CONSTRAINT FK_settings_media FOREIGN KEY (logo_media_id) REFERENCES dbo.media(id) ON DELETE SET NULL
	);
END;
GO

IF OBJECT_ID(N'dbo.articles', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.articles (
		id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_articles PRIMARY KEY,
		category_id bigint NULL,
		user_id bigint NOT NULL,
		thumbnail_id bigint NULL,
		title nvarchar(200) NOT NULL,
		slug varchar(220) NOT NULL,
		excerpt nvarchar(300) NULL,
		content nvarchar(max) NOT NULL,
		status varchar(10) NOT NULL CONSTRAINT DF_articles_status DEFAULT ('draft'),
		published_at datetime NULL,
		created_at datetime NOT NULL CONSTRAINT DF_articles_created_at DEFAULT (GETDATE()),
		updated_at datetime NULL,
		CONSTRAINT CK_articles_status CHECK (status IN ('draft', 'published')),
		CONSTRAINT FK_articles_categories FOREIGN KEY (category_id) REFERENCES dbo.categories(id) ON DELETE SET NULL,
		CONSTRAINT FK_articles_users FOREIGN KEY (user_id) REFERENCES dbo.users(id),
		CONSTRAINT FK_articles_media FOREIGN KEY (thumbnail_id) REFERENCES dbo.media(id) ON DELETE SET NULL,
		CONSTRAINT UQ_articles_slug UNIQUE (slug)
	);
END;
IF COL_LENGTH(N'dbo.articles', N'thumbnail_id') IS NULL ALTER TABLE dbo.articles ADD thumbnail_id bigint NULL;
IF COL_LENGTH(N'dbo.articles', N'slug') IS NULL ALTER TABLE dbo.articles ADD slug varchar(220) NULL;
IF COL_LENGTH(N'dbo.articles', N'excerpt') IS NULL ALTER TABLE dbo.articles ADD excerpt nvarchar(300) NULL;
IF COL_LENGTH(N'dbo.articles', N'status') IS NULL ALTER TABLE dbo.articles ADD status varchar(10) NOT NULL CONSTRAINT DF_articles_status_upgrade DEFAULT ('draft') WITH VALUES;
IF COL_LENGTH(N'dbo.articles', N'published_at') IS NULL ALTER TABLE dbo.articles ADD published_at datetime NULL;
GO
UPDATE dbo.articles
SET slug = LEFT(LOWER(REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(title)), N' ', '-'), N'&', 'dan'), N'/', '-')) + '-' + CONVERT(varchar(20), id), 220)
WHERE slug IS NULL OR LTRIM(RTRIM(slug)) = '';
UPDATE dbo.articles SET created_at = GETDATE() WHERE created_at IS NULL;
ALTER TABLE dbo.articles ALTER COLUMN title nvarchar(200) NOT NULL;
ALTER TABLE dbo.articles ALTER COLUMN slug varchar(220) NOT NULL;
ALTER TABLE dbo.articles ALTER COLUMN content nvarchar(max) NOT NULL;
ALTER TABLE dbo.articles ALTER COLUMN created_at datetime NOT NULL;
IF NOT EXISTS (
    SELECT 1 FROM sys.default_constraints AS dc
    INNER JOIN sys.columns AS c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
    WHERE dc.parent_object_id = OBJECT_ID(N'dbo.articles') AND c.name = N'created_at')
    ALTER TABLE dbo.articles ADD CONSTRAINT DF_articles_created_at_upgrade DEFAULT (GETDATE()) FOR created_at;
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_articles_status' AND parent_object_id = OBJECT_ID(N'dbo.articles'))
	ALTER TABLE dbo.articles ADD CONSTRAINT CK_articles_status CHECK (status IN ('draft', 'published'));
DECLARE @dropArticleForeignKeySql nvarchar(300);
IF EXISTS (
	SELECT 1 FROM sys.foreign_keys
	WHERE parent_object_id = OBJECT_ID(N'dbo.articles')
	  AND referenced_object_id = OBJECT_ID(N'dbo.categories')
	  AND delete_referential_action_desc <> N'SET_NULL')
BEGIN
	DECLARE @categoryForeignKey sysname;
	SELECT @categoryForeignKey = name FROM sys.foreign_keys
	WHERE parent_object_id = OBJECT_ID(N'dbo.articles')
	  AND referenced_object_id = OBJECT_ID(N'dbo.categories');
	SET @dropArticleForeignKeySql = N'ALTER TABLE dbo.articles DROP CONSTRAINT ' + QUOTENAME(@categoryForeignKey);
	EXEC sp_executesql @dropArticleForeignKeySql;
END;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.articles') AND referenced_object_id = OBJECT_ID(N'dbo.categories'))
	ALTER TABLE dbo.articles ADD CONSTRAINT FK_articles_categories_upgrade FOREIGN KEY (category_id) REFERENCES dbo.categories(id) ON DELETE SET NULL;

IF EXISTS (
	SELECT 1 FROM sys.foreign_keys
	WHERE parent_object_id = OBJECT_ID(N'dbo.articles')
	  AND referenced_object_id = OBJECT_ID(N'dbo.users')
	  AND delete_referential_action_desc <> N'NO_ACTION')
BEGIN
	DECLARE @userForeignKey sysname;
	SELECT @userForeignKey = name FROM sys.foreign_keys
	WHERE parent_object_id = OBJECT_ID(N'dbo.articles')
	  AND referenced_object_id = OBJECT_ID(N'dbo.users');
	SET @dropArticleForeignKeySql = N'ALTER TABLE dbo.articles DROP CONSTRAINT ' + QUOTENAME(@userForeignKey);
	EXEC sp_executesql @dropArticleForeignKeySql;
END;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID(N'dbo.articles') AND referenced_object_id = OBJECT_ID(N'dbo.users'))
	ALTER TABLE dbo.articles ADD CONSTRAINT FK_articles_users_upgrade FOREIGN KEY (user_id) REFERENCES dbo.users(id);

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_articles_media' AND parent_object_id = OBJECT_ID(N'dbo.articles'))
	ALTER TABLE dbo.articles ADD CONSTRAINT FK_articles_media FOREIGN KEY (thumbnail_id) REFERENCES dbo.media(id) ON DELETE SET NULL;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UQ_articles_slug' AND object_id = OBJECT_ID(N'dbo.articles'))
	CREATE UNIQUE INDEX UQ_articles_slug ON dbo.articles(slug);
GO

IF OBJECT_ID(N'dbo.profiles', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.profiles (
		id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_profiles PRIMARY KEY,
		full_name nvarchar(100) NOT NULL,
		headline nvarchar(150) NULL,
		about nvarchar(max) NULL,
		photo_id bigint NULL,
		cv_id bigint NULL,
		email varchar(100) NULL,
		phone varchar(30) NULL,
		location nvarchar(100) NULL,
		github_url varchar(255) NULL,
		linkedin_url varchar(255) NULL,
		instagram_url varchar(255) NULL,
		created_at datetime NOT NULL CONSTRAINT DF_profiles_created_at DEFAULT (GETDATE()),
		updated_at datetime NULL,
		CONSTRAINT FK_profiles_photo FOREIGN KEY (photo_id) REFERENCES dbo.media(id),
		CONSTRAINT FK_profiles_cv FOREIGN KEY (cv_id) REFERENCES dbo.media(id)
	);
END;
IF COL_LENGTH(N'dbo.profiles', N'history') IS NULL
    ALTER TABLE dbo.profiles ADD history nvarchar(max) NOT NULL CONSTRAINT DF_profiles_history_app DEFAULT (N'') WITH VALUES;
IF COL_LENGTH(N'dbo.profiles', N'vision') IS NULL
    ALTER TABLE dbo.profiles ADD vision nvarchar(max) NOT NULL CONSTRAINT DF_profiles_vision_app DEFAULT (N'') WITH VALUES;
IF COL_LENGTH(N'dbo.profiles', N'mission') IS NULL
    ALTER TABLE dbo.profiles ADD mission nvarchar(max) NOT NULL CONSTRAINT DF_profiles_mission_app DEFAULT (N'') WITH VALUES;
GO

IF OBJECT_ID(N'dbo.skills', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.skills (
		id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_skills PRIMARY KEY,
		name nvarchar(100) NOT NULL,
		skill_group nvarchar(50) NULL,
		level tinyint NOT NULL CONSTRAINT DF_skills_level DEFAULT (50),
		sort_order int NOT NULL CONSTRAINT DF_skills_sort_order DEFAULT (0),
		created_at datetime NOT NULL CONSTRAINT DF_skills_created_at DEFAULT (GETDATE()),
		updated_at datetime NULL,
		CONSTRAINT CK_skills_level CHECK (level BETWEEN 0 AND 100)
	);
END;
GO

IF OBJECT_ID(N'dbo.experiences', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.experiences (
		id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_experiences PRIMARY KEY,
		type varchar(15) NOT NULL,
		title nvarchar(150) NOT NULL,
		institution nvarchar(150) NOT NULL,
		start_date date NOT NULL,
		end_date date NULL,
		description nvarchar(max) NULL,
		created_at datetime NOT NULL CONSTRAINT DF_experiences_created_at DEFAULT (GETDATE()),
		updated_at datetime NULL,
		CONSTRAINT CK_experiences_type CHECK (type IN ('work', 'education', 'organization')),
		CONSTRAINT CK_experiences_date CHECK (end_date IS NULL OR end_date >= start_date)
	);
END;
GO

IF OBJECT_ID(N'dbo.projects', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.projects (
		id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_projects PRIMARY KEY,
		category_id bigint NULL,
		thumbnail_id bigint NULL,
		title nvarchar(200) NOT NULL,
		slug varchar(220) NOT NULL,
		description nvarchar(max) NOT NULL,
		tech_stack nvarchar(255) NULL,
		project_url varchar(255) NULL,
		repo_url varchar(255) NULL,
		project_date date NULL,
		is_featured bit NOT NULL CONSTRAINT DF_projects_is_featured DEFAULT (0),
		status varchar(10) NOT NULL CONSTRAINT DF_projects_status DEFAULT ('draft'),
		created_at datetime NOT NULL CONSTRAINT DF_projects_created_at DEFAULT (GETDATE()),
		updated_at datetime NULL,
		CONSTRAINT CK_projects_status CHECK (status IN ('draft', 'published')),
		CONSTRAINT FK_projects_categories FOREIGN KEY (category_id) REFERENCES dbo.categories(id) ON DELETE SET NULL,
		CONSTRAINT FK_projects_media FOREIGN KEY (thumbnail_id) REFERENCES dbo.media(id) ON DELETE SET NULL,
		CONSTRAINT UQ_projects_slug UNIQUE (slug)
	);
END;
GO

IF OBJECT_ID(N'dbo.certificates', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.certificates (
		id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_certificates PRIMARY KEY,
		image_id bigint NULL,
		title nvarchar(200) NOT NULL,
		issuer nvarchar(150) NOT NULL,
		issue_date date NULL,
		credential_url varchar(255) NULL,
		created_at datetime NOT NULL CONSTRAINT DF_certificates_created_at DEFAULT (GETDATE()),
		updated_at datetime NULL,
		CONSTRAINT FK_certificates_media FOREIGN KEY (image_id) REFERENCES dbo.media(id) ON DELETE SET NULL
	);
END;
GO

IF OBJECT_ID(N'dbo.messages', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.messages (
		id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_messages PRIMARY KEY,
		name nvarchar(100) NOT NULL,
		email varchar(100) NOT NULL,
		subject nvarchar(150) NULL,
		body nvarchar(max) NOT NULL,
		is_read bit NOT NULL CONSTRAINT DF_messages_is_read DEFAULT (0),
		created_at datetime NOT NULL CONSTRAINT DF_messages_created_at DEFAULT (GETDATE())
	);
END;
GO

IF OBJECT_ID(N'dbo.ServiceItems', N'U') IS NOT NULL
	EXEC sys.sp_executesql N'
		INSERT INTO dbo.projects (title, slug, description, status, created_at, updated_at)
		SELECT LEFT(s.Name, 200),
			   LEFT(LOWER(REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(s.Name)), N'' '', ''-''), N''&'', ''dan''), N''/'', ''-'')) + ''-legacy-'' + CONVERT(varchar(20), s.Id), 220),
			   s.Description, ''published'', CONVERT(datetime, s.CreatedAt), CONVERT(datetime, s.UpdatedAt)
		FROM dbo.ServiceItems AS s
		WHERE NOT EXISTS (
			SELECT 1 FROM dbo.projects AS p
			WHERE p.slug = LEFT(LOWER(REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(s.Name)), N'' '', ''-''), N''&'', ''dan''), N''/'', ''-'')) + ''-legacy-'' + CONVERT(varchar(20), s.Id), 220));';

IF OBJECT_ID(N'dbo.CompanyInformations', N'U') IS NOT NULL
	EXEC sys.sp_executesql N'
		INSERT INTO dbo.profiles (full_name, about, history, vision, mission, created_at, updated_at)
		SELECT N''Personal Portofolio'', i.Profile, i.History, i.Vision, i.Mission,
			   CONVERT(datetime, i.CreatedAt), CONVERT(datetime, i.UpdatedAt)
		FROM dbo.CompanyInformations AS i
		WHERE NOT EXISTS (
			SELECT 1 FROM dbo.profiles AS p
			WHERE p.about = i.Profile AND p.history = i.History
			  AND p.vision = i.Vision AND p.mission = i.Mission);';

IF OBJECT_ID(N'dbo.ServiceItems', N'U') IS NOT NULL
	EXEC sys.sp_executesql N'IF NOT EXISTS (SELECT 1 FROM dbo.ServiceItems) DROP TABLE dbo.ServiceItems;';
IF OBJECT_ID(N'dbo.CompanyInformations', N'U') IS NOT NULL
	EXEC sys.sp_executesql N'IF NOT EXISTS (SELECT 1 FROM dbo.CompanyInformations) DROP TABLE dbo.CompanyInformations;';
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_articles_status_published' AND object_id = OBJECT_ID(N'dbo.articles'))
	CREATE INDEX IX_articles_status_published ON dbo.articles(status, published_at DESC);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_articles_category' AND object_id = OBJECT_ID(N'dbo.articles'))
	CREATE INDEX IX_articles_category ON dbo.articles(category_id);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_projects_status_featured' AND object_id = OBJECT_ID(N'dbo.projects'))
	CREATE INDEX IX_projects_status_featured ON dbo.projects(status, is_featured);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_media_user' AND object_id = OBJECT_ID(N'dbo.media'))
	CREATE INDEX IX_media_user ON dbo.media(user_id);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.settings)
	INSERT INTO dbo.settings (site_name, tagline, contact_email, footer_text)
	VALUES (N'Personal Portofolio', N'Selamat datang di portofolio saya', 'email@example.com', N'© 2026 Personal Portofolio');

IF NOT EXISTS (SELECT 1 FROM dbo.categories)
BEGIN
	INSERT INTO dbo.categories (name, slug) VALUES
		(N'Web Development', 'web-development'),
		(N'Mobile', 'mobile'),
		(N'UI/UX', 'ui-ux'),
		(N'Tutorial', 'tutorial');
END;
GO
