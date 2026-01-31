const userId = sessionStorage.getItem("userId");

const API_BASE = "https://localhost:7225/api/SupportTicket";

if (userId) {

    const ticketForm = document.getElementById("ticketForm");

    if (ticketForm) {

        ticketForm.addEventListener("submit", async function (e) {

            e.preventDefault();

            const issue = document.getElementById("issueDescription").value;
 
            const response = await fetch(API_BASE, {

                method: "POST",

                headers: { "Content-Type": "application/json" },

                body: JSON.stringify({ userId, issueDescription: issue })

            });
 
            if (response.ok) {

                document.getElementById("issueDescription").value = "";

                loadUserTickets();

                showToast();

            } else {

                alert("Failed to create ticket");

            }

        });

    }
 
    async function loadUserTickets() {

        const response = await fetch(`${API_BASE}/user/${userId}`);

        const tickets = await response.json();
 
        const tbody = document.getElementById("ticketsBody");

        const count = document.getElementById("ticketCount");

        const empty = document.getElementById("emptyState");
 
        if (!tbody || !count || !empty) {

            console.warn("Ticket elements not found in DOM");

            return;

        }

        tbody.innerHTML = "";

        count.innerText = tickets.length;
 
        if (tickets.length === 0) {

            empty.style.display = "block";

            return;

        }
 
        empty.style.display = "none";
        
 
        tickets.forEach((t, index) => { // Added 'index' here

            // Map the data to a single string and set it once
            tbody.innerHTML = tickets.map((t, index) => `
    <tr>
        <td>${index + 1}</td> 
        <td>${t.customerName || 'You'}</td> 
        <td>${t.issueDescription}</td>
        <td>
            <span class="badge ${t.status === "Resolved" ? "bg-success" : "bg-warning"}">
                ${t.status}
            </span>
        </td>
    </tr>
`).join('');

        });

    }
 
    function showToast() {

        const toastEl = document.getElementById("successToast");

        if (toastEl) {

            const toast = new bootstrap.Toast(toastEl);

            toast.show();

        }

    }
 
    loadUserTickets();

} else {

    console.warn("User not logged in");

}
 
// =====================================================

// SUPPORT TICKETS (PHARMACIST)

// =====================================================
 
async function loadUser() {

    const response = await fetch(`${API_BASE}/pharmacist`);

    const tickets = await response.json();
 
    const tbody = document.getElementById("ticketsBody");
 
    if (!tbody) return;
 
    tbody.innerHTML = "";
 
    tickets.forEach((t, index) => { // Added 'index' here

        // Decide what to show in the last column

        let actionHtml = t.action === "Resolved"

            ? `<span class="badge bg-success">Resolved</span>`

            : `<button class="btn btn-success btn-sm" onclick="resolveTicket('${t.ticketId}')">Resolve</button>`;
 
        tbody.innerHTML += `
<tr>
<td>${index}</td> <td>${t.customerName}</td> <td>${t.issueDescription}</td>
<td>${t.action}</td>
<td>${new Date(t.createdDate).toLocaleString()}</td>
<td>${actionHtml}</td>
</tr>`;

    });
 
}
 
async function resolveTicket(ticketId) {

    const response = await fetch(`${API_BASE}/${ticketId}/resolve`, { method: "PATCH" });

    if (response.ok)

        loadUser();

    else alert("Failed to resolve ticket");

}

document.addEventListener("DOMContentLoaded", function () {

    loadUser();

})
 