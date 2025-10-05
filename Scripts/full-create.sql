-- MySQL 8.x, UTF8MB4
-- Catatan: TIDAK ada FOREIGN KEY/CASCADE. Relasi ditangani di level aplikasi/EF.

-- =========================================================
-- 1) USERS & ROLES
-- =========================================================
CREATE TABLE users (
  id               BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  email            VARCHAR(255) NOT NULL,
  full_name        VARCHAR(150) NOT NULL,
  password_hash    VARCHAR(255) NULL,           -- jika perlu auth internal
  is_active        TINYINT(1) NOT NULL DEFAULT 1,
  created_at       TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at       TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY ux_users_email (email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE roles (
  id         BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  code       VARCHAR(50) NOT NULL,   -- e.g. 'USER', 'AGENT', 'ADMIN'
  name       VARCHAR(100) NOT NULL,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY ux_roles_code (code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE user_roles (
  id         BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id    BIGINT UNSIGNED NOT NULL,
  role_id    BIGINT UNSIGNED NOT NULL,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY ix_user_roles_user (user_id),
  KEY ix_user_roles_role (role_id),
  UNIQUE KEY ux_user_role (user_id, role_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =========================================================
-- 2) MASTER/DICTIONARY (opsional; bisa juga pakai ENUM di EF)
-- =========================================================
CREATE TABLE priorities (
  id         BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  code       VARCHAR(30) NOT NULL,  -- 'LOW','MEDIUM','HIGH'
  name       VARCHAR(100) NOT NULL,
  sort_order INT NOT NULL DEFAULT 0,
  PRIMARY KEY (id),
  UNIQUE KEY ux_priorities_code (code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE statuses (
  id         BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  code       VARCHAR(30) NOT NULL,  -- 'OPEN','IN_PROGRESS','CLOSED','OVERDUE'
  name       VARCHAR(100) NOT NULL,
  is_terminal TINYINT(1) NOT NULL DEFAULT 0, -- CLOSED = terminal
  sort_order INT NOT NULL DEFAULT 0,
  PRIMARY KEY (id),
  UNIQUE KEY ux_statuses_code (code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =========================================================
-- 3) TICKETS (inti requirement: create, lifecycle, SLA)
-- =========================================================
CREATE TABLE tickets (
  id                   BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  requester_id         BIGINT UNSIGNED NOT NULL,       -- users.id (no FK)
  current_assignee_id  BIGINT UNSIGNED NULL,           -- users.id (no FK)
  title                VARCHAR(200) NOT NULL,
  description          TEXT NOT NULL,
  priority_code        VARCHAR(30) NOT NULL,           -- refer ke priorities.code (soft)
  status_code          VARCHAR(30) NOT NULL,           -- refer ke statuses.code (soft)
  category             VARCHAR(100) NULL,
  due_date             DATETIME NULL,                  -- dipakai SLA/Overdue
  closed_at            DATETIME NULL,
  created_at           TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at           TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY ix_tickets_requester (requester_id),
  KEY ix_tickets_assignee (current_assignee_id),
  KEY ix_tickets_status (status_code),
  KEY ix_tickets_priority (priority_code),
  KEY ix_tickets_due (due_date),
  KEY ix_tickets_dash (status_code, priority_code)     -- bantu agregasi dashboard
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =========================================================
-- 4) KOMENTAR (diskusi tiket)
-- =========================================================
CREATE TABLE ticket_comments (
  id          BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  ticket_id   BIGINT UNSIGNED NOT NULL, -- tickets.id (no FK)
  author_id   BIGINT UNSIGNED NOT NULL, -- users.id (no FK)
  body        TEXT NOT NULL,
  created_at  TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY ix_comments_ticket (ticket_id),
  KEY ix_comments_author (author_id),
  FULLTEXT KEY ft_comments_body (body)   -- opsional: pencarian cepat
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =========================================================
-- 5) RIWAYAT STATUS (audit lifecycle)
-- =========================================================
CREATE TABLE ticket_status_history (
  id           BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  ticket_id    BIGINT UNSIGNED NOT NULL, -- tickets.id (no FK)
  old_status   VARCHAR(30) NULL,
  new_status   VARCHAR(30) NOT NULL,
  changed_by   BIGINT UNSIGNED NOT NULL, -- users.id (no FK)
  note         VARCHAR(500) NULL,
  changed_at   TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY ix_tsh_ticket (ticket_id),
  KEY ix_tsh_changedby (changed_by),
  KEY ix_tsh_newstatus (new_status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =========================================================
-- 6) RIWAYAT ASSIGNMENT (siapa pegang & kapan)
-- =========================================================
CREATE TABLE ticket_assignment_history (
  id            BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  ticket_id     BIGINT UNSIGNED NOT NULL, -- tickets.id (no FK)
  assignee_id   BIGINT UNSIGNED NOT NULL, -- users.id (no FK)
  assigned_by   BIGINT UNSIGNED NOT NULL, -- users.id (no FK)
  assigned_at   TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  unassigned_at TIMESTAMP NULL,
  note          VARCHAR(500) NULL,
  PRIMARY KEY (id),
  KEY ix_tah_ticket (ticket_id),
  KEY ix_tah_assignee (assignee_id),
  KEY ix_tah_assignedby (assigned_by)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =========================================================
-- 7) ATTACHMENTS (untuk PDF/tangkapan layar/log dsb.)
-- =========================================================
CREATE TABLE ticket_attachments (
  id            BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  ticket_id     BIGINT UNSIGNED NOT NULL, -- tickets.id (no FK)
  uploaded_by   BIGINT UNSIGNED NOT NULL, -- users.id (no FK)
  file_name     VARCHAR(255) NOT NULL,
  mime_type     VARCHAR(100) NULL,
  size_bytes    BIGINT UNSIGNED NULL,
  storage_path  VARCHAR(500) NOT NULL,    -- path/S3 key/URL
  uploaded_at   TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY ix_attach_ticket (ticket_id),
  KEY ix_attach_uploader (uploaded_by)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =========================================================
-- 8) SLA RULES (target due berdasarkan priority)
-- =========================================================
CREATE TABLE sla_rules (
  id             BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  priority_code  VARCHAR(30) NOT NULL,     -- match tickets.priority_code
  target_hours   INT NOT NULL,             -- contoh: HIGH=24, MEDIUM=48, LOW=72
  is_business_hours TINYINT(1) NOT NULL DEFAULT 0, -- jika butuh kalkulasi jam kerja
  created_at     TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at     TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY ux_sla_priority (priority_code)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =========================================================
-- 9) JOB LOGS (tracking updater Overdue / report bulanan)
-- =========================================================
CREATE TABLE job_runs (
  id          BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  job_name    VARCHAR(100) NOT NULL,        -- e.g. 'SLA_Overdue_Updater','Monthly_Report'
  started_at  DATETIME NOT NULL,
  finished_at DATETIME NULL,
  status      VARCHAR(20) NOT NULL,         -- 'SUCCESS','FAILED','PARTIAL'
  message     VARCHAR(1000) NULL,
  PRIMARY KEY (id),
  KEY ix_job_runs_job (job_name),
  KEY ix_job_runs_time (started_at)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =========================================================
-- 10) NOTIFICATIONS (opsional)
-- =========================================================
CREATE TABLE notifications (
  id           BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  user_id      BIGINT UNSIGNED NOT NULL,
  ticket_id    BIGINT UNSIGNED NULL,
  type         VARCHAR(50) NOT NULL,    -- 'ASSIGNED','STATUS_CHANGED','COMMENT','OVERDUE'
  payload_json JSON NULL,
  is_read      TINYINT(1) NOT NULL DEFAULT 0,
  created_at   TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY ix_notif_user (user_id),
  KEY ix_notif_ticket (ticket_id),
  KEY ix_notif_type (type),
  KEY ix_notif_unread (is_read)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- =========================================================
-- 11) PRESEED MINIMAL (opsional)
-- =========================================================
INSERT INTO roles (code, name) VALUES
('USER','Regular User'),('AGENT','IT Agent'),('ADMIN','Administrator');

INSERT INTO priorities (code, name, sort_order) VALUES
('LOW','Low',1),('MEDIUM','Medium',2),('HIGH','High',3);

INSERT INTO statuses (code, name, is_terminal, sort_order) VALUES
('OPEN','Open',0,1),('IN_PROGRESS','In Progress',0,2),('CLOSED','Closed',1,3),('OVERDUE','Overdue',0,4);

INSERT INTO sla_rules (priority_code, target_hours, is_business_hours) VALUES
('HIGH',24,0),('MEDIUM',48,0),('LOW',72,0);
