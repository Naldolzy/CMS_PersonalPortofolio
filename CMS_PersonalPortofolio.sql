-- =====================================================
-- CMS Personal Portofolio (Kelompok 1) - SQL Server / SSMS
-- UAS Web Administrasi
-- =====================================================

IF DB_ID('CMS_PersonalPortofolio') IS NULL
    CREATE DATABASE CMS_PersonalPortofolio;
GO

USE CMS_PersonalPortofolio;
GO

-- =====================================================
-- A. TABEL WAJIB (fitur wajib semua tema)
-- =====================================================

-- 1. Login/Logout + Manajemen Pengguna
CREATE TABLE users (
    id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    name        NVARCHAR(100) NOT NULL,
    email       VARCHAR(100)  NOT NULL UNIQUE,
    password    VARCHAR(255)  NOT NULL,            -- simpan HASH (bcrypt/argon2), bukan teks asli
    role        VARCHAR(20)   NOT NULL DEFAULT 'admin',
    is_active   BIT           NOT NULL DEFAULT 1,
    created_at  DATETIME      NOT NULL DEFAULT GETDATE(),
    updated_at  DATETIME      NULL,
    CONSTRAINT CK_users_role CHECK (role IN ('admin', 'editor'))
);
GO

-- 4. Manajemen Kategori
CREATE TABLE categories (
    id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    name        NVARCHAR(100) NOT NULL,
    slug        VARCHAR(120)  NOT NULL UNIQUE,
    description NVARCHAR(255) NULL,
    created_at  DATETIME      NOT NULL DEFAULT GETDATE(),
    updated_at  DATETIME      NULL
);
GO

-- 5. Manajemen Media (upload gambar/berkas)
CREATE TABLE media (
    id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    user_id     BIGINT        NOT NULL,            -- siapa yang upload
    file_name   VARCHAR(255)  NOT NULL,            -- nama asli
    file_path   VARCHAR(255)  NOT NULL,            -- lokasi simpan, mis. uploads/2026/foto.jpg
    file_type   VARCHAR(100)  NULL,                -- mime type: image/png, application/pdf
    file_size   BIGINT        NULL,                -- dalam byte
    alt_text    NVARCHAR(150) NULL,
    created_at  DATETIME      NOT NULL DEFAULT GETDATE(),
    updated_at  DATETIME      NULL,
    CONSTRAINT FK_media_users FOREIGN KEY (user_id) REFERENCES users(id)
);
GO

-- 8. Pengaturan Website (nama, logo, kontak)
CREATE TABLE settings (
    id             BIGINT IDENTITY(1,1) PRIMARY KEY,
    site_name      NVARCHAR(150) NOT NULL,
    tagline        NVARCHAR(200) NULL,
    logo_media_id  BIGINT        NULL,
    contact_email  VARCHAR(100)  NULL,
    contact_phone  VARCHAR(30)   NULL,
    address        NVARCHAR(255) NULL,
    footer_text    NVARCHAR(200) NULL,
    created_at     DATETIME      NOT NULL DEFAULT GETDATE(),
    updated_at     DATETIME      NULL,
    CONSTRAINT FK_settings_media FOREIGN KEY (logo_media_id)
        REFERENCES media(id) ON DELETE SET NULL
);
GO

-- 3. Manajemen Artikel/Blog
CREATE TABLE articles (
    id            BIGINT IDENTITY(1,1) PRIMARY KEY,
    category_id   BIGINT        NULL,
    user_id       BIGINT        NOT NULL,
    thumbnail_id  BIGINT        NULL,
    title         NVARCHAR(200) NOT NULL,
    slug          VARCHAR(220)  NOT NULL UNIQUE,   -- URL halaman publik
    excerpt       NVARCHAR(300) NULL,
    content       NVARCHAR(MAX) NOT NULL,
    status        VARCHAR(10)   NOT NULL DEFAULT 'draft',
    published_at  DATETIME      NULL,
    created_at    DATETIME      NOT NULL DEFAULT GETDATE(),
    updated_at    DATETIME      NULL,
    CONSTRAINT CK_articles_status CHECK (status IN ('draft', 'published')),
    CONSTRAINT FK_articles_categories FOREIGN KEY (category_id)
        REFERENCES categories(id) ON DELETE SET NULL,
    CONSTRAINT FK_articles_users FOREIGN KEY (user_id)
        REFERENCES users(id),
    CONSTRAINT FK_articles_media FOREIGN KEY (thumbnail_id)
        REFERENCES media(id) ON DELETE SET NULL
);
GO

-- =====================================================
-- B. TABEL KHUSUS TEMA PERSONAL PORTFOLIO
-- =====================================================

-- Profil pemilik (cukup 1 baris)
CREATE TABLE profiles (
    id            BIGINT IDENTITY(1,1) PRIMARY KEY,
    full_name     NVARCHAR(100) NOT NULL,
    headline      NVARCHAR(150) NULL,              -- mis. "Web Developer"
    about         NVARCHAR(MAX) NULL,              -- deskripsi singkat / bio
    photo_id      BIGINT        NULL,
    cv_id         BIGINT        NULL,              -- file CV (PDF) dari media
    email         VARCHAR(100)  NULL,
    phone         VARCHAR(30)   NULL,
    location      NVARCHAR(100) NULL,
    github_url    VARCHAR(255)  NULL,
    linkedin_url  VARCHAR(255)  NULL,
    instagram_url VARCHAR(255)  NULL,
    created_at    DATETIME      NOT NULL DEFAULT GETDATE(),
    updated_at    DATETIME      NULL,
    CONSTRAINT FK_profiles_photo FOREIGN KEY (photo_id) REFERENCES media(id),
    CONSTRAINT FK_profiles_cv    FOREIGN KEY (cv_id)    REFERENCES media(id)
);
GO

-- Keahlian
CREATE TABLE skills (
    id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    name        NVARCHAR(100) NOT NULL,            -- mis. "Laravel", "SQL Server"
    skill_group NVARCHAR(50)  NULL,                -- mis. "Backend", "Database", "Soft Skill"
    level       TINYINT       NOT NULL DEFAULT 50, -- 0-100
    sort_order  INT           NOT NULL DEFAULT 0,
    created_at  DATETIME      NOT NULL DEFAULT GETDATE(),
    updated_at  DATETIME      NULL,
    CONSTRAINT CK_skills_level CHECK (level BETWEEN 0 AND 100)
);
GO

-- Pengalaman (kerja / pendidikan / organisasi)
CREATE TABLE experiences (
    id           BIGINT IDENTITY(1,1) PRIMARY KEY,
    type         VARCHAR(15)   NOT NULL,
    title        NVARCHAR(150) NOT NULL,           -- posisi / jurusan
    institution  NVARCHAR(150) NOT NULL,           -- perusahaan / kampus / organisasi
    start_date   DATE          NOT NULL,
    end_date     DATE          NULL,               -- NULL = masih berjalan
    description  NVARCHAR(MAX) NULL,
    created_at   DATETIME      NOT NULL DEFAULT GETDATE(),
    updated_at   DATETIME      NULL,
    CONSTRAINT CK_experiences_type CHECK (type IN ('work', 'education', 'organization')),
    CONSTRAINT CK_experiences_date CHECK (end_date IS NULL OR end_date >= start_date)
);
GO

-- Proyek / portofolio
CREATE TABLE projects (
    id            BIGINT IDENTITY(1,1) PRIMARY KEY,
    category_id   BIGINT        NULL,
    thumbnail_id  BIGINT        NULL,
    title         NVARCHAR(200) NOT NULL,
    slug          VARCHAR(220)  NOT NULL UNIQUE,
    description   NVARCHAR(MAX) NOT NULL,
    tech_stack    NVARCHAR(255) NULL,              -- "PHP, Laravel, SQL Server"
    project_url   VARCHAR(255)  NULL,              -- link demo
    repo_url      VARCHAR(255)  NULL,              -- link GitHub
    project_date  DATE          NULL,
    is_featured   BIT           NOT NULL DEFAULT 0,
    status        VARCHAR(10)   NOT NULL DEFAULT 'draft',
    created_at    DATETIME      NOT NULL DEFAULT GETDATE(),
    updated_at    DATETIME      NULL,
    CONSTRAINT CK_projects_status CHECK (status IN ('draft', 'published')),
    CONSTRAINT FK_projects_categories FOREIGN KEY (category_id)
        REFERENCES categories(id) ON DELETE SET NULL,
    CONSTRAINT FK_projects_media FOREIGN KEY (thumbnail_id)
        REFERENCES media(id) ON DELETE SET NULL
);
GO

-- Sertifikat / pencapaian
CREATE TABLE certificates (
    id             BIGINT IDENTITY(1,1) PRIMARY KEY,
    image_id       BIGINT        NULL,
    title          NVARCHAR(200) NOT NULL,
    issuer         NVARCHAR(150) NOT NULL,         -- penerbit
    issue_date     DATE          NULL,
    credential_url VARCHAR(255)  NULL,
    created_at     DATETIME      NOT NULL DEFAULT GETDATE(),
    updated_at     DATETIME      NULL,
    CONSTRAINT FK_certificates_media FOREIGN KEY (image_id)
        REFERENCES media(id) ON DELETE SET NULL
);
GO

-- (Opsional) Formulir kontak dari pengunjung
CREATE TABLE messages (
    id          BIGINT IDENTITY(1,1) PRIMARY KEY,
    name        NVARCHAR(100) NOT NULL,
    email       VARCHAR(100)  NOT NULL,
    subject     NVARCHAR(150) NULL,
    body        NVARCHAR(MAX) NOT NULL,
    is_read     BIT           NOT NULL DEFAULT 0,
    created_at  DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- =====================================================
-- C. INDEX (bantu query halaman publik)
-- =====================================================
CREATE INDEX IX_articles_status_published ON articles(status, published_at DESC);
CREATE INDEX IX_articles_category          ON articles(category_id);
CREATE INDEX IX_projects_status_featured   ON projects(status, is_featured);
CREATE INDEX IX_media_user                 ON media(user_id);
GO

-- =====================================================
-- D. DATA AWAL (seed)
-- =====================================================
-- Catatan: akun admin dibuat dari aplikasi (password di-hash oleh kode),
-- jangan insert password teks biasa di sini.

INSERT INTO settings (site_name, tagline, contact_email, footer_text)
VALUES (N'Personal Portofolio', N'Selamat datang di portofolio saya', 'email@example.com', N'© 2026 Personal Portofolio');

INSERT INTO categories (name, slug) VALUES
 (N'Web Development', 'web-development'),
 (N'Mobile',          'mobile'),
 (N'UI/UX',           'ui-ux'),
 (N'Tutorial',        'tutorial');
GO
