INSERT INTO resident_types (id, name)
VALUES
    (1, 'Home'),
    (2, 'Department')
ON CONFLICT (id) DO UPDATE
    SET name = EXCLUDED.name;
