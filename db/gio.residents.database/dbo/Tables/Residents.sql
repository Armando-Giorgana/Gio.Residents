CREATE TABLE IF NOT EXISTS residents (
    id      INTEGER      GENERATED ALWAYS AS IDENTITY NOT NULL,
    name    VARCHAR(100) NOT NULL,
    type_id SMALLINT     NOT NULL,
    CONSTRAINT pk_residents PRIMARY KEY (id),
    CONSTRAINT fk_residents_resident_types_type_id
        FOREIGN KEY (type_id) REFERENCES resident_types (id)
);

CREATE INDEX IF NOT EXISTS ix_residents_type_id ON residents (type_id);
