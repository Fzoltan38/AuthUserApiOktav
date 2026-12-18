CREATE DATABASE IF NOT EXISTS authuser CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE authuser;

CREATE TABLE IF NOT EXISTS roles (
  id char(36) NOT NULL,
  name varchar(30) DEFAULT NULL,
  regTime datetime DEFAULT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY name (name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS users (
  id char(36) NOT NULL,
  name varchar(30) DEFAULT NULL,
  email varchar(60) DEFAULT NULL,
  password text,
  salt text,
  regTime datetime DEFAULT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY name1 (name, email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS userrole (
  userId char(36) NOT NULL,
  roleId char(36) NOT NULL,
  PRIMARY KEY (userId, roleId),
  KEY roleId (roleId),
  KEY userId (userId, roleId),
  CONSTRAINT userrole_ibfk_1 FOREIGN KEY (userId) REFERENCES users (id) ON DELETE CASCADE,
  CONSTRAINT userrole_ibfk_2 FOREIGN KEY (roleId) REFERENCES roles (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

SET @van = (SELECT COUNT(*) FROM information_schema.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'users' AND COLUMN_NAME = 'shoeSize');
SET @parancs = IF(@van = 0, 'ALTER TABLE users ADD COLUMN shoeSize int DEFAULT NULL', 'DO 0');
PREPARE utasitas FROM @parancs;
EXECUTE utasitas;
DEALLOCATE PREPARE utasitas;

SET @van = (SELECT COUNT(*) FROM information_schema.STATISTICS
            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'users' AND INDEX_NAME = 'email');
SET @parancs = IF(@van = 0, 'ALTER TABLE users ADD UNIQUE KEY email (email)', 'DO 0');
PREPARE utasitas FROM @parancs;
EXECUTE utasitas;
DEALLOCATE PREPARE utasitas;

CREATE TABLE IF NOT EXISTS products (
  id char(36) NOT NULL,
  name varchar(60) NOT NULL,
  price int NOT NULL,
  image varchar(100) DEFAULT NULL,
  regTime datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  UNIQUE KEY name (name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS orders (
  id char(36) NOT NULL,
  userId char(36) NOT NULL,
  orderTime datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
  KEY userId (userId),
  CONSTRAINT orders_ibfk_1 FOREIGN KEY (userId) REFERENCES users (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS orderitems (
  orderId char(36) NOT NULL,
  productId char(36) NOT NULL,
  size int NOT NULL,
  quantity int NOT NULL,
  unitPrice int NOT NULL,
  PRIMARY KEY (orderId, productId, size),
  KEY productId (productId),
  CONSTRAINT orderitems_ibfk_1 FOREIGN KEY (orderId) REFERENCES orders (id) ON DELETE CASCADE,
  CONSTRAINT orderitems_ibfk_2 FOREIGN KEY (productId) REFERENCES products (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT IGNORE INTO products (id, name, price, image) VALUES
  (UUID(), 'Street Runner', 29990, 'cipo1.jpg'),
  (UUID(), 'Cloud High', 36990, 'cipo2.jpg'),
  (UUID(), 'Retro Court', 24990, 'cipo3.jpg');

INSERT IGNORE INTO roles (id, name, regTime) VALUES (UUID(), 'admin', NOW());

INSERT IGNORE INTO users (id, name, email, password, salt, regTime) VALUES
  (UUID(), 'Admin', 'admin@sneakerzona.hu', 'PEXiiTWwqcgBFZKRqixwguGDicC6v6/blqrrSls94XY=', 'Jt3hteDWjzGOKHi61ASJVg==', NOW());

INSERT IGNORE INTO userrole (userId, roleId)
SELECT u.id, r.id FROM users u, roles r
WHERE u.email = 'admin@sneakerzona.hu' AND r.name = 'admin';
