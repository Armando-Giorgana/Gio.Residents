CREATE TABLE IF NOT EXISTS resident_types (
    id   SMALLINT    NOT NULL,
    name VARCHAR(50) NOT NULL,
    CONSTRAINT pk_resident_types PRIMARY KEY (id)
);
