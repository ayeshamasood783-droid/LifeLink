CREATE TABLE "Hospitals"
(
    "Id" UUID PRIMARY KEY,
    "Name" VARCHAR(150) NOT NULL,
    "Email" VARCHAR(150) NOT NULL UNIQUE,
    "Phone" VARCHAR(20) NOT NULL,
    "Address" VARCHAR(250) NOT NULL,
    "City" VARCHAR(100) NOT NULL,
    "LicenseNumber" VARCHAR(100) NOT NULL UNIQUE,
    "ApprovalStatus" INTEGER NOT NULL DEFAULT 1,
    "CreatedAtUtc" TIMESTAMP WITH TIME ZONE NOT NULL
);

CREATE TABLE "BloodInventories"
(
    "Id" UUID PRIMARY KEY,
    "HospitalId" UUID NOT NULL,
    "BloodGroup" INTEGER NOT NULL,
    "UnitsAvailable" INTEGER NOT NULL DEFAULT 0,
    "LastUpdatedUtc" TIMESTAMP WITH TIME ZONE NOT NULL,

    CONSTRAINT "FK_BloodInventories_Hospitals"
    FOREIGN KEY ("HospitalId")
    REFERENCES "Hospitals"("Id")
    ON DELETE CASCADE,

    CONSTRAINT "UQ_Hospital_BloodGroup"
    UNIQUE ("HospitalId", "BloodGroup")
);

CREATE TABLE "BloodRequests"
(
    "Id" UUID PRIMARY KEY,
    "HospitalId" UUID NOT NULL,
    "BloodGroup" INTEGER NOT NULL,
    "UnitsRequired" INTEGER NOT NULL,
    "PatientName" VARCHAR(100) NOT NULL,
    "ContactNumber" VARCHAR(20) NOT NULL,
    "HospitalAddress" VARCHAR(250) NOT NULL,
    "Notes" VARCHAR(500),
    "Status" INTEGER NOT NULL DEFAULT 1,
    "CreatedAtUtc" TIMESTAMP WITH TIME ZONE NOT NULL,

    CONSTRAINT "FK_BloodRequests_Hospitals"
    FOREIGN KEY ("HospitalId")
    REFERENCES "Hospitals"("Id")
    ON DELETE CASCADE
);