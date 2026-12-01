CREATE ROLE IF NOT EXISTS 'admin', 'recepcios', 'paciens';

GRANT SELECT, INSERT, UPDATE ON `orvosok`.* TO 'admin';

GRANT SELECT, INSERT, UPDATE ON `orvosok`.`idopontok` TO 'recepcios';
GRANT SELECT ON `orvosok`.`orvosok` TO 'recepcios';

GRANT SELECT ON `orvosok`.`jelentkezesek` TO 'paciens';

CREATE USER IF NOT EXISTS 'kalman'@'%' IDENTIFIED BY 'kalman';
CREATE USER IF NOT EXISTS 'akos'@'%' IDENTIFIED BY 'akos';
CREATE USER IF NOT EXISTS 'emese'@'%' IDENTIFIED BY 'emese';
CREATE USER IF NOT EXISTS 'marika'@'%' IDENTIFIED BY 'marika';
CREATE USER IF NOT EXISTS 'laszlone'@'%' IDENTIFIED BY 'laszlone';

GRANT 'admin' TO 'kalman'@'%';
GRANT 'recepcios' TO 'akos'@'%', 'emese'@'%';
GRANT 'paciens' TO 'marika'@'%', 'laszlone'@'%';

SET DEFAULT ROLE 'admin' TO 'kalman'@'%';
SET DEFAULT ROLE 'recepcios' TO 'akos'@'%', 'emese'@'%';
SET DEFAULT ROLE 'paciens' TO 'marika'@'%', 'laszlone'@'%';

-- FLUSH PRIVILEGES;
