import { useEffect, useState } from "react";

import {
    hospitalService,
    type Hospital,
    type BloodInventory,
    type BloodRequest,
    type HospitalRegistration
} from "../services/hospitalService";

const bloodGroups = [
    "A Positive",
    "A Negative",
    "B Positive",
    "B Negative",
    "AB Positive",
    "AB Negative",
    "O Positive",
    "O Negative"
];

export default function HospitalDashboard() {
    const [hospitals, setHospitals] = useState<Hospital[]>([]);
    const [selectedId, setSelectedId] = useState("");
    const [inventory, setInventory] = useState<BloodInventory[]>([]);
    const [requests, setRequests] = useState<BloodRequest[]>([]);
    const [message, setMessage] = useState("");
    const [error, setError] = useState("");

    const [hospitalForm, setHospitalForm] =
        useState<HospitalRegistration>({
            name: "",
            email: "",
            phone: "",
            address: "",
            city: "",
            licenseNumber: ""
        });

    const [inventoryForm, setInventoryForm] =
        useState<BloodInventory>({
            bloodGroup: 1,
            unitsAvailable: 0
        });

    const [requestForm, setRequestForm] = useState({
        bloodGroup: 1,
        unitsRequired: 1,
        patientName: "",
        contactNumber: "",
        hospitalAddress: "",
        notes: ""
    });

    async function loadHospitals() {
        try {
            const data = await hospitalService.getHospitals();
            setHospitals(data);
        } catch (err) {
            setError(String(err));
        }
    }

    async function loadHospitalData(id: string) {
        try {
            const [inventoryData, requestData] =
                await Promise.all([
                    hospitalService.getInventory(id),
                    hospitalService.getRequests(id)
                ]);

            setInventory(inventoryData);
            setRequests(requestData);
        } catch (err) {
            setError(String(err));
        }
    }

    useEffect(() => {
        loadHospitals();
    }, []);

    useEffect(() => {
        if (selectedId) {
            loadHospitalData(selectedId);
        } else {
            setInventory([]);
            setRequests([]);
        }
    }, [selectedId]);

    async function registerHospital(
        e: React.FormEvent<HTMLFormElement>
    ) {
        e.preventDefault();
        setMessage("");
        setError("");

        try {
            await hospitalService.registerHospital(hospitalForm);

            setMessage(
                "Hospital registered! Awaiting approval."
            );

            setHospitalForm({
                name: "",
                email: "",
                phone: "",
                address: "",
                city: "",
                licenseNumber: ""
            });

            await loadHospitals();
        } catch (err) {
            setError(String(err));
        }
    }

    async function deleteHospital(id: string) {
        if (!window.confirm(
            "Are you sure you want to delete this hospital?"
        )) return;

        try {
            await hospitalService.deleteHospital(id);

            if (selectedId === id) {
                setSelectedId("");
            }

            setMessage("Hospital deleted successfully.");
            await loadHospitals();
        } catch (err) {
            setError(String(err));
        }
    }

    async function saveInventory(
        e: React.FormEvent<HTMLFormElement>
    ) {
        e.preventDefault();

        if (!selectedId) {
            setError("Select a hospital first.");
            return;
        }

        try {
            await hospitalService.updateInventory(
                selectedId,
                inventoryForm
            );

            setMessage("Blood inventory updated.");
            await loadHospitalData(selectedId);
        } catch (err) {
            setError(String(err));
        }
    }

    async function createBloodRequest(
        e: React.FormEvent<HTMLFormElement>
    ) {
        e.preventDefault();

        if (!selectedId) {
            setError("Select a hospital first.");
            return;
        }

        try {
            await hospitalService.createRequest(
                selectedId,
                requestForm
            );

            setMessage("Blood request submitted.");

            setRequestForm({
                bloodGroup: 1,
                unitsRequired: 1,
                patientName: "",
                contactNumber: "",
                hospitalAddress: "",
                notes: ""
            });

            await loadHospitalData(selectedId);
        } catch (err) {
            setError(String(err));
        }
    }

    return (
        <main className="dashboard">

            <header className="header">
                <div>
                    <h1>LifeLink</h1>
                    <p>Hospital Management System</p>
                </div>

                <span className="header-label">
                    Hospital Portal
                </span>
            </header>

            {message && (
                <div className="success">{message}</div>
            )}

            {error && (
                <div className="error">{error}</div>
            )}

            <section className="section">
                <h2>Hospital Registration</h2>

                <form
                    className="form-grid"
                    onSubmit={registerHospital}
                >
                    <input
                        placeholder="Hospital Name"
                        value={hospitalForm.name}
                        onChange={e => setHospitalForm({
                            ...hospitalForm,
                            name: e.target.value
                        })}
                        required
                    />

                    <input
                        type="email"
                        placeholder="Email"
                        value={hospitalForm.email}
                        onChange={e => setHospitalForm({
                            ...hospitalForm,
                            email: e.target.value
                        })}
                        required
                    />

                    <input
                        placeholder="Phone"
                        value={hospitalForm.phone}
                        onChange={e => setHospitalForm({
                            ...hospitalForm,
                            phone: e.target.value
                        })}
                        required
                    />

                    <input
                        placeholder="City"
                        value={hospitalForm.city}
                        onChange={e => setHospitalForm({
                            ...hospitalForm,
                            city: e.target.value
                        })}
                        required
                    />

                    <input
                        placeholder="Address"
                        value={hospitalForm.address}
                        onChange={e => setHospitalForm({
                            ...hospitalForm,
                            address: e.target.value
                        })}
                        required
                    />

                    <input
                        placeholder="License Number"
                        value={hospitalForm.licenseNumber}
                        onChange={e => setHospitalForm({
                            ...hospitalForm,
                            licenseNumber: e.target.value
                        })}
                        required
                    />

                    <button type="submit">
                        Register Hospital
                    </button>
                </form>
            </section>

            <section className="section">
                <h2>Registered Hospitals</h2>

                <div className="hospital-list">
                    {hospitals.map(hospital => (
                        <div className="hospital-card" key={hospital.id}>
                            <div>
                                <h3>{hospital.name}</h3>
                                <p>{hospital.city}</p>
                                <p>{hospital.email}</p>

                                <span className="status">
                                    {HospitalStatus(
                                        hospital.approvalStatus
                                    )}
                                </span>
                            </div>

                            <div className="actions">
                                <button
                                    onClick={() =>
                                        setSelectedId(hospital.id)
                                    }
                                >
                                    Manage
                                </button>

                                <button
                                    className="delete"
                                    onClick={() =>
                                        deleteHospital(hospital.id)
                                    }
                                >
                                    Delete
                                </button>
                            </div>
                        </div>
                    ))}

                    {hospitals.length === 0 && (
                        <p>No hospitals registered yet.</p>
                    )}
                </div>
            </section>

            <section className="section">
                <h2>Hospital Management</h2>

                <select
                    value={selectedId}
                    onChange={e => setSelectedId(e.target.value)}
                >
                    <option value="">Select Hospital</option>

                    {hospitals.map(h => (
                        <option key={h.id} value={h.id}>
                            {h.name}
                        </option>
                    ))}
                </select>

                {selectedId && (
                    <>
                        <h3>Blood Inventory</h3>

                        <form
                            className="form-grid"
                            onSubmit={saveInventory}
                        >
                            <select
                                value={inventoryForm.bloodGroup}
                                onChange={e =>
                                    setInventoryForm({
                                        ...inventoryForm,
                                        bloodGroup: Number(e.target.value)
                                    })
                                }
                            >
                                {bloodGroups.map((group, index) => (
                                    <option
                                        key={index}
                                        value={index + 1}
                                    >
                                        {group}
                                    </option>
                                ))}
                            </select>

                            <input
                                type="number"
                                min="0"
                                placeholder="Available Units"
                                value={inventoryForm.unitsAvailable}
                                onChange={e =>
                                    setInventoryForm({
                                        ...inventoryForm,
                                        unitsAvailable: Number(e.target.value)
                                    })
                                }
                                required
                            />

                            <button type="submit">
                                Update Inventory
                            </button>
                        </form>

                        <div className="inventory-list">
                            {inventory.map(item => (
                                <div
                                    className="inventory-item"
                                    key={item.bloodGroup}
                                >
                                    <strong>
                                        {bloodGroups[item.bloodGroup - 1]}
                                    </strong>

                                    <span>
                                        {item.unitsAvailable} units
                                    </span>
                                </div>
                            ))}
                        </div>

                        <h3>Create Blood Request</h3>

                        <form
                            className="form-grid"
                            onSubmit={createBloodRequest}
                        >
                            <select
                                value={requestForm.bloodGroup}
                                onChange={e =>
                                    setRequestForm({
                                        ...requestForm,
                                        bloodGroup: Number(e.target.value)
                                    })
                                }
                            >
                                {bloodGroups.map((group, index) => (
                                    <option
                                        key={index}
                                        value={index + 1}
                                    >
                                        {group}
                                    </option>
                                ))}
                            </select>

                            <input
                                type="number"
                                min="1"
                                placeholder="Units Required"
                                value={requestForm.unitsRequired}
                                onChange={e =>
                                    setRequestForm({
                                        ...requestForm,
                                        unitsRequired: Number(e.target.value)
                                    })
                                }
                                required
                            />

                            <input
                                placeholder="Patient Name"
                                value={requestForm.patientName}
                                onChange={e =>
                                    setRequestForm({
                                        ...requestForm,
                                        patientName: e.target.value
                                    })
                                }
                                required
                            />

                            <input
                                placeholder="Contact Number"
                                value={requestForm.contactNumber}
                                onChange={e =>
                                    setRequestForm({
                                        ...requestForm,
                                        contactNumber: e.target.value
                                    })
                                }
                                required
                            />

                            <input
                                placeholder="Hospital Address"
                                value={requestForm.hospitalAddress}
                                onChange={e =>
                                    setRequestForm({
                                        ...requestForm,
                                        hospitalAddress: e.target.value
                                    })
                                }
                                required
                            />

                            <input
                                placeholder="Additional Notes"
                                value={requestForm.notes}
                                onChange={e =>
                                    setRequestForm({
                                        ...requestForm,
                                        notes: e.target.value
                                    })
                                }
                            />

                            <button type="submit">
                                Submit Blood Request
                            </button>
                        </form>

                        <h3>Blood Requests</h3>

                        {requests.map(request => (
                            <div
                                className="request-card"
                                key={request.id}
                            >
                                <strong>{request.patientName}</strong>

                                <p>
                                    {bloodGroups[request.bloodGroup - 1]}
                                    {" — "}
                                    {request.unitsRequired} units
                                </p>

                                <span>
                                    {RequestStatus(request.status)}
                                </span>
                            </div>
                        ))}
                    </>
                )}
            </section>

        </main>
    );
}

function HospitalStatus(status: number) {
    return ["Unknown", "Pending", "Approved", "Rejected"][status] ??
        "Unknown";
}

function RequestStatus(status: number) {
    return [
        "Unknown",
        "Pending",
        "Approved",
        "Rejected",
        "Fulfilled",
        "Cancelled"
    ][status] ?? "Unknown";
}