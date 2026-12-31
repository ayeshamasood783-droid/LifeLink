const API_URL = "http://localhost:5000/api/hospitals";

export interface Hospital {
    id: string;
    name: string;
    email: string;
    phone: string;
    address: string;
    city: string;
    licenseNumber: string;
    approvalStatus: number;
    createdAtUtc: string;
}

export interface HospitalRegistration {
    name: string;
    email: string;
    phone: string;
    address: string;
    city: string;
    licenseNumber: string;
}

export interface BloodInventory {
    bloodGroup: number;
    unitsAvailable: number;
}

export interface BloodRequest {
    id: string;
    hospitalId: string;
    bloodGroup: number;
    unitsRequired: number;
    patientName: string;
    contactNumber: string;
    hospitalAddress: string;
    notes: string;
    status: number;
    createdAtUtc: string;
}

async function checkResponse(response: Response) {
    if (!response.ok) {
        const message = await response.text();
        throw new Error(message || "Request failed");
    }

    if (response.status === 204) return null;

    return response.json();
}

export const hospitalService = {
    async getHospitals(): Promise<Hospital[]> {
        const response = await fetch(API_URL);
        return checkResponse(response);
    },

    async registerHospital(
        data: HospitalRegistration
    ): Promise<Hospital> {
        const response = await fetch(API_URL, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(data)
        });

        return checkResponse(response);
    },

    async updateHospital(
        id: string,
        data: Partial<HospitalRegistration>
    ) {
        const response = await fetch(`${API_URL}/${id}`, {
            method: "PUT",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(data)
        });

        return checkResponse(response);
    },

    async deleteHospital(id: string) {
        const response = await fetch(`${API_URL}/${id}`, {
            method: "DELETE"
        });

        return checkResponse(response);
    },

    async getInventory(id: string): Promise<BloodInventory[]> {
        const response = await fetch(
            `${API_URL}/${id}/inventory`
        );

        return checkResponse(response);
    },

    async updateInventory(
        id: string,
        data: BloodInventory
    ) {
        const response = await fetch(
            `${API_URL}/${id}/inventory`,
            {
                method: "PUT",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(data)
            }
        );

        return checkResponse(response);
    },

    async getRequests(id: string): Promise<BloodRequest[]> {
        const response = await fetch(
            `${API_URL}/${id}/requests`
        );

        return checkResponse(response);
    },

    async createRequest(
        id: string,
        data: Omit<BloodRequest, "id" | "hospitalId" | "status" | "createdAtUtc">
    ) {
        const response = await fetch(
            `${API_URL}/${id}/requests`,
            {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(data)
            }
        );

        return checkResponse(response);
    }
};