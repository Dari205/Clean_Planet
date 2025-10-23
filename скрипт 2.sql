USE Clean_Planeta
GO

-- Связь между Partner_Services и Partners
CREATE TABLE Partner_Service_Links (
    id INT IDENTITY(1,1) PRIMARY KEY,
    partner_service_id INT NOT NULL,
    partner_id INT NOT NULL,
    FOREIGN KEY (partner_service_id) REFERENCES Partner_Services(id),
    FOREIGN KEY (partner_id) REFERENCES Partners(id)
);

-- Связь между Partner_Services и Service
CREATE TABLE Service_Links (
    id INT IDENTITY(1,1) PRIMARY KEY,
    partner_service_id INT NOT NULL,
    service_id INT NOT NULL,
    FOREIGN KEY (partner_service_id) REFERENCES Partner_Services(id),
    FOREIGN KEY (service_id) REFERENCES Service(id)
);

-- Связь между Service и Service_Types
CREATE TABLE Service_Type_Links (
    id INT IDENTITY(1,1) PRIMARY KEY,
    service_id INT NOT NULL,
    service_type_id INT NOT NULL,
    FOREIGN KEY (service_id) REFERENCES Service(id),
    FOREIGN KEY (service_type_id) REFERENCES Service_Types(id)
);