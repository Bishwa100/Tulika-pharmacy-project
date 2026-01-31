
//    //const SAMPLE = [
//    //    { id: 1, name: 'Paracetamol', category: 'Tablet', price: 24.50, stock: 120, expiry: '2026-03-15' },
//    //    { id: 2, name: 'Cough Syrup', category: 'Syrup', price: 89.00, stock: 45, expiry: '2025-11-02' },
//    //    { id: 3, name: 'Amoxicillin', category: 'Tablet', price: 149.99, stock: 80, expiry: '2027-01-20' },
//    //    { id: 4, name: 'Vitamin B12', category: 'Injection', price: 220.00, stock: 30, expiry: '2025-08-05' },
//    //    { id: 5, name: 'Antacid', category: 'Syrup', price: 75.00, stock: 60, expiry: '2026-06-12' },
//    //    { id: 6, name: 'Ibuprofen', category: 'Tablet', price: 59.00, stock: 95, expiry: '2026-12-31' },
//    //    { id: 7, name: 'Saline', category: 'Injection', price: 199.00, stock: 25, expiry: '2025-04-10' },
//    //    { id: 8, name: 'Cetirizine', category: 'Tablet', price: 39.50, stock: 140, expiry: '2027-09-09' },
//    //    { id: 9, name: 'ORS', category: 'Syrup', price: 49.00, stock: 75, expiry: '2025-12-01' },
//    //    { id: 10, name: 'Insulin', category: 'Injection', price: 480.00, stock: 20, expiry: '2025-03-30' },
//    //    { id: 11, name: 'Azithromycin', category: 'Tablet', price: 210.00, stock: 42, expiry: '2026-10-10' },
//    //    { id: 12, name: 'Cefixime', category: 'Tablet', price: 189.00, stock: 38, expiry: '2026-05-15' },
//    //    { id: 13, name: 'Calcium Syrup', category: 'Syrup', price: 115.00, stock: 58, expiry: '2026-07-22' }
//    //];
//    let prescriptions = JSON.parse(localStorage.getItem("prescriptions")) || [];
//let tickets = JSON.parse(localStorage.getItem("tickets")) || [];
//let bills = [];
//    // State & config
//    const PAGE_SIZE = 6;
    
//    let currentPage = 1;

//    // Utils
//    const fmtPrice = v => (Number(v) || 0).toFixed(2);
//    const fmtDate = iso => {
//        if (!iso) return '—';
//        const d = new Date(iso);
//        return d.toLocaleDateString(undefined, { day: '2-digit', month: 'short', year: 'numeric' });
//    };

//    // Render functions
//    function renderTable(page = 1) {
//        const tbody = document.getElementById('medTbody');
//        tbody.innerHTML = '';

//        const start = (page - 1) * PAGE_SIZE;
//        const items = medicines.slice(start, start + PAGE_SIZE);

//        if (items.length === 0) {
//            const tr = document.createElement('tr');
//            const td = document.createElement('td');
//            td.colSpan = 7;
//            td.style.textAlign = 'center';
//            td.style.padding = '20px';
//            td.textContent = 'No medicines available.';
//            tr.appendChild(td);
//            tbody.appendChild(tr);
//            return;
//        }

//        items.forEach(m => {
//            const tr = document.createElement('tr');

//            tr.innerHTML = `
//          <td>${m.id}</td>
//          <td>${escapeHtml(m.name)}</td>
//          <td><span class="badge-cat">${escapeHtml(m.category)}</span></td>
//          <td style="text-align:right">${fmtPrice(m.price)}</td>
//          <td style="text-align:right">${m.stock}</td>
//          <td>${fmtDate(m.expiry)}</td>
//          <td style="text-align:center">
//            <button class="action-btn btn-edit" onclick="onEdit(${m.id})">Edit</button>
//            <button class="action-btn btn-delete" onclick="onDelete(${m.id})">Delete</button>
//          </td>
//        `;
//            tbody.appendChild(tr);
//        });
//    }

//    function renderPagination() {
//        const wrap = document.getElementById('pagination');
//        wrap.innerHTML = '';
//        const total = Math.max(1, Math.ceil(medicines.length / PAGE_SIZE));

//        const addItem = (label, page, active = false, disabled = false) => {
//            const li = document.createElement('li');
//            li.className = 'page-item' + (active ? ' active' : '');
//            const a = document.createElement('a');
//            a.className = 'page-link';
//            a.href = '#';
//            a.textContent = label;
//            if (!disabled) {
//                a.addEventListener('click', function (e) { e.preventDefault(); goToPage(page); });
//            } else {
//                a.style.opacity = '0.5'; a.style.pointerEvents = 'none';
//            }
//            li.appendChild(a);
//            wrap.appendChild(li);
//        };

//        // Prev
//        addItem('Prev', Math.max(1, currentPage - 1), false, currentPage === 1);

//        // page numbers (windowed)
//        const maxButtons = 7;
//        let start = 1, end = total;
//        if (total > maxButtons) {
//            const half = Math.floor(maxButtons / 2);
//            start = Math.max(1, currentPage - half);
//            end = start + maxButtons - 1;
//            if (end > total) { end = total; start = end - maxButtons + 1; }
//        }
//        for (let p = start; p <= end; p++) addItem(p, p, p === currentPage, false);

//        // Next
//        addItem('Next', Math.min(total, currentPage + 1), false, currentPage === total);
//    }

//    function goToPage(p) {
//        const total = Math.max(1, Math.ceil(medicines.length / PAGE_SIZE));
//        if (p < 1) p = 1;
//        if (p > total) p = total;
//        currentPage = p;
//        renderTable(currentPage);
//        renderPagination();
//        document.getElementById('medTable').scrollIntoView({ behavior: 'smooth', block: 'start' });
//    }

//    // CRUD
//    function openAdd() {
//        document.getElementById('modalTitle').textContent = 'Add Medicine';
//        document.getElementById('medId').value = '';
//        document.getElementById('medicineForm').reset();
//        new bootstrap.Modal(document.getElementById('medicineModal')).show();
//    }

//    function onEdit(id) {
//        const item = medicines.find(x => x.id === id);
//        if (!item) return;
//        document.getElementById('modalTitle').textContent = 'Edit Medicine';
//        document.getElementById('medId').value = item.id;
//        document.getElementById('medName').value = item.name;
//        document.getElementById('medCategory').value = item.category;
//        document.getElementById('medPrice').value = item.price;
//        document.getElementById('medStock').value = item.stock;
//        document.getElementById('medExpiry').value = item.expiry;
//        new bootstrap.Modal(document.getElementById('medicineModal')).show();
//    }

//    function onDelete(id) {
//        if (!confirm('Delete this medicine?')) return;
//        medicines = medicines.filter(x => x.id !== id);
//        const totalPages = Math.max(1, Math.ceil(medicines.length / PAGE_SIZE));
//        if (currentPage > totalPages) currentPage = totalPages;
//        renderTable(currentPage);
//        renderPagination();
//    }

//function saveMedicine() {

//    const medicine = {
//        medicineName: $("#medName").val(),
//        category: $("#medCategory").val(),
//        price: parseFloat($("#medPrice").val()),
//        stockQuantity: parseInt($("#medStock").val()),
//        expiryDate: new Date($("#medExpiry").val()).toISOString(),
//        imagePath: $("#medImage").val()
//    };

//    $.ajax({
//        url: '/Medicine/Create',
//        type: 'POST',
//        contentType: 'application/json',
//        data: JSON.stringify(medicine),
//        success: function () {
//            alert('Pharmacist saved successfully');

//            $('#medicineForm')[0].reset();
//            bootstrap.Modal.getInstance(
//                document.getElementById('medicineModal')
//            ).hide();

//            currentPage = 1;
//            renderTable(currentPage);
//            renderMedicinesTable(); // reload table
//        },
//        error: function () {
//            alert('Error saving medicine');
//        }
        
//    });
//}
    
       

//    function generateId() {
//        return medicines.reduce((m, x) => Math.max(m, Number(x.id) || 0), 0) + 1;
//    }

//    // small escape
//    function escapeHtml(s) {
//        if (typeof s !== 'string') return s;
//        return s.replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
//    }

//    // init
//    function init() {
//        medicines = SAMPLE.map(x => ({ ...x }));
//        currentPage = 1;
//        renderTable(currentPage);
//        renderPagination();
//    }

//    // Helpers
//    function logActivity(text) {
//        activity.unshift({ text, time: new Date().toLocaleString() });
//        if (activity.length > 20) activity.pop();
//        renderActivity();
//    }

//    function renderActivity() {
//        const ul = $("#activityLog").empty();
//        activity.forEach(a => ul.append(`<li>${a.time} — ${a.text}</li>`));
//    }

//    // Render functions
//function renderMedicinesTable() {
//    $.get('/Medicine/GetAll', function (data) {
//        const tbody = $('#medTBody');
//        tbody.empty();
//        const lowBadge = m.stock <= 10 ? `<span class="badge badge-low text-white">Low</span>` : "";
//        data.forEach(m => {
//            const row = `   
//        <tr>
//        <td>${m.id}</td>
//        <td>${m.name}</td>
//        <td>${m.category}</td>
//        <td>${m.price.toFixed(2)}</td>
//        <td>${m.stock} ${lowBadge}</td>
//        <td>${m.expiry}</td>
//        <td class="table-actions">
//            <button class="btn btn-sm btn-outline-primary edit-med" data-id="${m.id}">Edit</button>
//            <button class="btn btn-sm btn-outline-danger del-med" data-id="${m.id}">Delete</button>
//        </td>
//        </tr>
        
//    `;
//            tbody.append(row);
//        });
//        // refill bill select
//        const select = $("#billMedSelect").empty();
//        medicines.forEach(m => select.append(`<option value="${m.id}">${m.name} — ₹${m.price.toFixed(2)} (Stock ${m.stock})</option>`));
    
//});
//}

//    function validatePrescription(id) {
//        // Find the index of the prescription
//        const idx = prescriptions.findIndex(p => p.id == id);
//        if (idx === -1) return;

//        // (Optional) If you still want to mark it validated before removing:
//        prescriptions[idx].status = "VALIDATED";
//        logActivity?.(`Prescription #${id} validated by pharmacist`);
//        const hasValidated = prescriptions[idx].status;
//        if (hasValidated) {
//            setTimeout(function () {
//                prescriptions.splice(idx, 1);
//            }, 2000);
//        }

//        // Remove it from the array


//        // Persist and rerender
//        localStorage.setItem("prescriptions", JSON.stringify(prescriptions));
//        renderPrescriptions();
//        renderDashboardWidgets();
//    }
//    function renderPrescriptions() {
//        const tbody = $("#presTable tbody").empty();
//        prescriptions.forEach(p => {
//            tbody.append(`
//        <tr>
//        <td>${p.id}</td>
//        <td>${p.customer}</td>
//        <td>${p.doctor}</td>
//        <td>${p.issued}</td>
//        <td>${p.status}</td>
//        <td>
//            <button class="btn btn-sm btn-primary"
//                                    onclick="viewPrescription('${p.prescriptionId}')">
//                                View
//                            </button>
//        </td>
//        </tr>
//    `);
//        });
//}
//async function viewPrescription(id) {
   
//        window.location.href = `/Prescription/ViewPrescription?id=${id}`;
    
//}
//    function loadUser() {
//        location.reload();
//    }
//    function renderBills() {
//        const tbody = $("#billsTable tbody").empty();
//        bills.forEach(b => {
//            tbody.append(`
//        <tr>
//        <td>${b.id}</td>
//        <td>${b.customer}</td>
//        <td>₹${b.amount.toFixed(2)}</td>
//        <td>${b.date}</td>
//        <td>${b.status}</td>
//        <td>
//            ${b.status === "PENDING" ? `<button class="btn btn-sm btn-success pay-bill" data-id="${b.id}">Pay</button>` : ""}
//            <button class="btn btn-sm btn-outline-secondary view-bill" data-id="${b.id}">View</button>
//        </td>
//        </tr>
//    `);
//        });
//    }

//    function renderTickets() {
//        const tbody = $("#ticketsTable tbody").empty();
//        tickets.forEach(t => {
//            tbody.append(`
//        <tr>
//        <td>${t.id}</td>
//        <td>${t.customer}</td>
//        <td>${t.issue}</td>
//        <td>${t.status}</td>
//        <td>${t.created}</td>
//        <td>
//            ${t.status === "OPEN" ? `<button type="button" class="btn btn-sm btn-success resolve-ticket" data-id="${t.id}">Resolve</button>` : ""}
//        </td>
//        </tr>
//    `);
//        });
//    }

//    function renderDashboardWidgets() {
//        // Low stock
//        $("#lowStockList").empty();
//        medicines.filter(m => m.stock <= 10).forEach(m => {
//            $("#lowStockList").append(`<div>${m.name} <span class="float-end badge bg-danger">${m.stock}</span></div>`);
//        });
//        if ($("#lowStockList").is(':empty')) $("#lowStockList").append(`<div class="text-muted">No low-stock items</div>`);

//        // Pending prescriptions
//        $("#pendingPresList").empty();
//        const pend = prescriptions.filter(p => p.status === "PENDING");
//        if (pend.length) pend.forEach(p => $("#pendingPresList").append(`<div>${p.customer} (${p.doctor})</div>`));
//        else $("#pendingPresList").append(`<div class="text-muted">None</div>`);

//        // Today's bills (just sample)
//        $("#todaysBills").empty();
//        bills.slice(0, 3).forEach(b => $("#todaysBills").append(`<div>Bill #${b.id} ₹${b.amount.toFixed(2)}</div>`));

//        // Open tickets
//        $("#openTickets").empty();
//        const openTs = tickets.filter(t => t.status === "OPEN");
//        if (openTs.length) openTs.forEach(t => $("#openTickets").append(`<div>${t.customer}</div>`));
//        else $("#openTickets").append(`<div class="text-muted">No open tickets</div>`);
//    }
   
//    // Page nav
//    $(function () {
//        // initial render
//        renderMedicinesTable();
//        renderPrescriptions();
//        renderBills();
//        renderTickets();
//        renderDashboardWidgets();
//        renderActivity();

//        // sidebar navigation

//        // open add medicine
//        $("#openAddMedicine, #btnAddMedicine").click(function () {
//            $("#medModalTitle").text("Add Medicine");
//            $("#medicineForm")[0].reset();
//            $("#medId").val("");
//            const md = new bootstrap.Modal(document.getElementById('medicineModal'));
//            md.show();
//        });

//        // save medicine (add/edit)
        

//        // edit / delete medicine
//        $(document).on("click", ".edit-med", function () {
//            const id = $(this).data("id");
//            const m = medicines.find(x => x.id == id);
//            $("#medId").val(m.id);
//            $("#medName").val(m.name);
//            $("#medCategory").val(m.category);
//            $("#medPrice").val(m.price);
//            $("#medStock").val(m.stock);
//            $("#medExpiry").val(m.expiry);
//            $("#medModalTitle").text("Edit Medicine");
//            new bootstrap.Modal(document.getElementById('medicineModal')).show();
//        });

//        $(document).on("click", ".del-med", function () {
//            const id = $(this).data("id");
//            if (!confirm("Delete medicine?")) return;
//            const m = medicines.find(x => x.id == id);
//            medicines = medicines.filter(x => x.id != id);
//            renderMedicinesTable();
//            renderDashboardWidgets();
//            logActivity(`Medicine deleted: ${m.name}`);
//        });

//        // upload prescription
//        $("#openUploadPres, #btnUploadPrescription").click(function () {
//            $("#uploadPresForm")[0].reset();
//            new bootstrap.Modal(document.getElementById('uploadPresModal')).show();
//        });

//        $("#uploadPresForm").submit(function (e) {
//            e.preventDefault();
//            const id = prescriptions.length ? Math.max(...prescriptions.map(p => p.id)) + 1 : 1;
//            const p = {
//                id,
//                customer: $("#presCustomer").val(),
//                doctor: $("#presDoctor").val(),
//                issued: $("#presIssued").val(),
//                status: "PENDING"
//            };
//            prescriptions.push(p);
//            renderPrescriptions();
//            renderDashboardWidgets();
//            logActivity(`Prescription uploaded for ${p.customer}`);
//            bootstrap.Modal.getInstance(document.getElementById('uploadPresModal')).hide();
//        });

//        // validate pres

//        $(document).on("click", ".validate-pres", function () {
//            const id = $(this).data("id");
//            const idx = prescriptions.findIndex(x => x.id == id);
//            if (idx === -1) return;

//            if (!confirm(`Mark prescription #${id} as VALIDATED and remove it?`)) return;

//            // (Optional) mark before removing
//            prescriptions[idx].status = "VALIDATED";
//            logActivity?.(`Prescription #${id} validated by pharmacist`);

//            // Remove from array
//            const hasValidated = prescriptions[idx].status;
//            if (hasValidated) {
//                setTimeout(function () {
//                    prescriptions.splice(idx, 1);
//                }, 2000);
//            }

//            // Persist and rerender
//            localStorage.setItem("prescriptions", JSON.stringify(prescriptions));
//            renderPrescriptions();
//            renderDashboardWidgets();
//        });

//        $(document).on("click", ".del-pres", function () {
//            const id = $(this).data("id");
//            prescriptions = prescriptions.filter(x => x.id != id);
//            renderPrescriptions();
//            renderDashboardWidgets();
//            logActivity(`Prescription #${id} deleted`);
//        });

//        // billing - open new bill
//        $("#newBillBtn").click(function () {
//            $("#billForm")[0].reset();
//            $("#billCart tbody").empty();
//            $("#grandTotal").text("0.00");
//            $("#billDate").val(new Date().toISOString().slice(0, 10));
//            new bootstrap.Modal(document.getElementById('billModal')).show();
//        });

//        let billCart = [];

//        $("#addToCartBtn").click(function () {
//            const medId = parseInt($("#billMedSelect").val());
//            const qty = parseInt($("#billQty").val()) || 1;
//            const med = medicines.find(m => m.id == medId);
//            if (!med) return alert("Select medicine");
//            if (qty > med.stock) {
//                if (!confirm("Quantity exceeds stock. Continue?")) return;
//            }
//            const item = { medId, name: med.name, price: med.price, qty };
//            billCart.push(item);
//            renderCart();
//        });

//        function renderCart() {
//            const tbody = $("#billCart tbody").empty();
//            let total = 0;
//            billCart.forEach((it, idx) => {
//                const subtotal = it.price * it.qty;
//                total += subtotal;
//                tbody.append(`<tr>
//        <td>${it.name}</td><td>₹${it.price.toFixed(2)}</td><td>${it.qty}</td><td>₹${subtotal.toFixed(2)}</td>
//        <td><button class="btn btn-sm btn-outline-danger remove-cart" data-index="${idx}">Remove</button></td>
//        </tr>`);
//            });
//            $("#grandTotal").text(`₹${total.toFixed(2)}`);
//        }

//        $(document).on("click", ".remove-cart", function () {
//            const idx = $(this).data("index");
//            billCart.splice(idx, 1);
//            renderCart();
//        });

//        $("#billForm").submit(function (e) {
//            e.preventDefault();
//            if (!billCart.length) return alert("Add medicines to bill first");
//            const id = bills.length ? Math.max(...bills.map(b => b.id)) + 1 : 1;
//            const total = billCart.reduce((s, i) => s + i.price * i.qty, 0);
//            const bill = { id, customer: $("#billCustomer").val(), amount: total, date: $("#billDate").val(), status: "PENDING" };
//            bills.unshift(bill);
//            // reduce stock locally for demo
//            billCart.forEach(it => {
//                const med = medicines.find(m => m.id == it.medId);
//                if (med) med.stock = Math.max(0, med.stock - it.qty);
//            });
//            billCart = [];
//            renderBills();
//            renderMedicinesTable();
//            renderDashboardWidgets();
//            logActivity(`Bill #${id} generated for ${bill.customer} - ₹${bill.amount.toFixed(2)}`);
//            bootstrap.Modal.getInstance(document.getElementById('billModal')).hide();
//        });

//        // pay bill
//        $(document).on("click", ".pay-bill", function () {
//            const id = $(this).data("id");
//            const bill = bills.find(b => b.id == id);
//            if (!bill) return;
//            $("#payBillId").val(bill.id);
//            $("#payAmountText").text(`₹${bill.amount.toFixed(2)}`);
//            $("#payMethod").val("Cash");
//            new bootstrap.Modal(document.getElementById('paymentModal')).show();
//        });

//        $("#paymentForm").submit(function (e) {
//            e.preventDefault();
//            const id = parseInt($("#payBillId").val());
//            const bill = bills.find(b => b.id == id);
//            if (!bill) return;
//            bill.status = "PAID";
//            renderBills();
//            renderDashboardWidgets();
//            logActivity(`Bill #${id} paid via ${$("#payMethod").val()}`);
//            bootstrap.Modal.getInstance(document.getElementById('paymentModal')).hide();
//        });

//        // tickets
//        $("#createTicketBtn").click(function () { $("#ticketForm")[0].reset(); new bootstrap.Modal(document.getElementById('ticketModal')).show(); });
//        $("#ticketForm").submit(function (e) {
//            e.preventDefault();
//            const id = tickets.length ? Math.max(...tickets.map(t => t.id)) + 1 : 1;
//            const t = {
//                id: $("#currentUserId").text().trim(),
//                customer: $("#welcomeUser").text().trim(),
//                issue: $("#issueDescription").val(),
//                status: "OPEN",
//                created: new Date().toISOString().slice(0, 10)
//            };
//            tickets.push(t);
//            localStorage.setItem("tickets", JSON.stringify(tickets));
//            renderTickets();
//            renderDashboardWidgets();
//            logActivity(`Ticket #${id} created by ${t.customer}`);
//            bootstrap.Modal.getInstance(document.getElementById('ticketModal')).hide();
//        });


//        $(document).on("click", ".resolve-ticket", function (e) {
//            e.preventDefault(); // Prevents navigation/form submit if button is <a> or inside a form

//            const id = $(this).data("id");
//            if (id === undefined || id === null) {
//                console.warn("resolve-ticket clicked but data-id is missing");
//                return;
//            }

//            // Find ticket by id
//            const idx = tickets.findIndex(x => String(x.id) === String(id));
//            if (idx === -1) {
//                console.warn(`Ticket with id ${id} not found`);
//                return;
//            }

//            // Update status immediately for visual feedback
//            tickets[idx].status = "RESOLVED";
//            // Optionally re-render right away to show status change
//            renderTickets();
//            renderDashboardWidgets();

//            // Delay removal to allow any animations or to show resolved state
//            setTimeout(function () {
//                // Re-find to avoid stale index issues if list changed
//                const removeIdx = tickets.findIndex(x => String(x.id) === String(id));
//                if (removeIdx !== -1) {
//                    setTimeout(function () {
//                        tickets.splice(removeIdx, 1);
//                    }, 2000);

//                }

//                // Persist AFTER removal
//                localStorage.setItem("tickets", JSON.stringify(tickets));

//                // Re-render AFTER removal
//                renderTickets();
//                renderDashboardWidgets();

//                // Log AFTER successful persistence/removal
//                logActivity(`Ticket #${id} resolved`);
//            }, 2000);
//        });

//        let user = localStorage.getItem("currentUser");
//        if (user) {
//            document.getElementById("welcomeUser").innerText = "" + user;
//        } else {
//            document.getElementById("welcomeUser").innerText = "Welcome, Guest";
//        }
//        // simple profile load/save
//        $("#profileUsername").val("pharmacist_user");
//        $("#profileEmail").val("pharmacist@example.com");
//        $("#profileForm").submit(function (e) {
//            e.preventDefault();
//            logActivity("Profile updated");
//            alert("Profile saved (demo)");
//        });

//        // refresh dashboard
//        $("#refreshDashboard").click(function () { renderDashboardWidgets(); alert("Dashboard refreshed (demo)"); });

//        // initial UI state
//        $(".nav-link[data-page='dashboard']").click();

//    }); // end doc ready
//    // Generic utilities for both pages
//    if (!localStorage.getItem("prescriptions")) {
//        localStorage.setItem("prescriptions", JSON.stringify([]));
//    }
//    // Format currency
//    function formatCurrency(amount) {
//        return new Intl.NumberFormat('en-IN', {
//            style: 'currency',
//            currency: 'INR'
//        }).format(amount);
//    }

//    // Validate file size
//    function validateFileSize(file, maxSizeMB = 5) {
//        const maxSizeBytes = maxSizeMB * 1024 * 1024;
//        return file.size <= maxSizeBytes;
//    }

//    // Validate file type
//    function validateFileType(file, allowedTypes = ['application/pdf', 'image/jpeg', 'image/png', 'image/jpg']) {
//        return allowedTypes.includes(file.type);
//    }

//    // Show toast notification
//    function showToast(message, type = 'info') {
//        const toastHTML = `
//        <div class="toast align-items-center text-white bg-${type === 'error' ? 'danger' : type === 'success' ? 'success' : 'info'}" role="alert">
//            <div class="d-flex">
//                <div class="toast-body">
//                    ${message}
//                </div>
//                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="toast"></button>
//            </div>
//        </div>
//    `;

//        const toastContainer = document.createElement('div');
//        toastContainer.className = 'position-fixed bottom-0 end-0 p-3';
//        toastContainer.style.zIndex = '11';
//        toastContainer.innerHTML = toastHTML;
//        document.body.appendChild(toastContainer);

//        const bootstrap = window.bootstrap;
//        const toast = new bootstrap.Toast(toastContainer.querySelector('.toast'));
//        toast.show();

//        setTimeout(() => document.body.removeChild(toastContainer), 5000);
//    }

//    // Smooth scroll
//    function smoothScroll(selector) {
//        const element = document.querySelector(selector);
//        if (element) {
//            element.scrollTo({ top: 0, behavior: 'smooth' });
//        }
//    }

//    // Log for debugging
//    function logDebug(message, data = null) {
//        if (data) {
//            console.log(`[Pharma] ${message}:`, data);
//        } else {
//            console.log(`[Pharma] ${message}`);
//        }
//    }

//    // Initialize page
//    document.addEventListener('DOMContentLoaded', function () {
//        logDebug('Pharma system initialized');
//    });

//    let medicines = [
//        {
//            id: 1,
//            name: "Aspirin 500mg",
//            brand: "Bayer",
//            quantity: 1,
//            price: 150,
//            image: "../images/aspirin.webp"
//        },
//        {
//            id: 2,
//            name: "Paracetamol 650mg",
//            brand: "Calpol",
//            quantity: 1,
//            price: 120,
//            image: "../images/paracetamol.webp"
//        },
//        {
//            id: 3,
//            name: "Amoxicillin 250mg",
//            brand: "Augmentin",
//            quantity: 1,
//            price: 140,
//            image: "../images/amoxicillin.webp"
//        },
//        {
//            id: 4,
//            name: "Cough Syrup",
//            brand: "Nature's Gift",
//            quantity: 1,
//            price: 180,
//            image: "../images/cough-syrup.webp"
//        },
//        {
//            id: 5,
//            name: "Vitamin Injection",
//            brand: "HealthPlus",
//            quantity: 2,
//            price: 250,
//            image: "../images/Vitamin-Injections.webp"
//        }
//    ];

//    // Render medicines on page load
//    $(document).ready(function () {
//        renderMedicines(medicines);
//    });

//    if (!localStorage.getItem("prescriptions")) {
//        localStorage.setItem("prescriptions", JSON.stringify([]));
//    }

//    function renderMedicines(medicineList) {
//        let html = '';
//        let totalPrice = 0;

//        medicineList.forEach(medicine => {
//            const itemTotal = medicine.quantity * medicine.price;
//            totalPrice += itemTotal;
//            html += `
//        <div class="medicine-card mb-3" data-id="${medicine.id}">
//            <div class="row align-items-center">
//                <div class="col-auto">
//                    <div class="medicine-icon">
//                        ${medicine.image.includes(".webp")
//                    ? `<img src="${medicine.image}" alt="${medicine.name}" style="width:45px; height:45px; object-fit:contain;">`
//                    : medicine.image
//                }
//                    </div>
//                </div>
 
//                <div class="col">
//                    <h6 class="mb-1 fw-bold text-dark">${medicine.name}</h6>
//                    <small class="text-muted">Brand: ${medicine.brand}</small>
//                </div>
//                <div class="col-auto text-center">
//                    <small class="d-block text-muted">Qty</small>
//                    <strong>${medicine.quantity}</strong>
//                </div>
//                <div class="col-auto text-end">
//                    <small class="d-block text-muted">Price</small>
//                    <strong class="text-primary">₹${itemTotal.toLocaleString()}</strong>
//                </div>
//                <div class="col-auto">
//                    <button class="btn btn-sm btn-outline-danger remove-medicine" data-id="${medicine.id}">
//                        <i class="bi bi-dash"></i>
//                    </button>
//                    <button class="btn btn-sm btn-outline-success add-medicine" data-id="${medicine.id}">
//                        <i class="bi bi-plus"></i>
//                    </button>
//                </div>
 
//            </div>
//        </div>
//        <hr>
//        `;
//        });

//        html += `
//        <div class="row mt-4">
//            <div class="col-6">
//                <h5>Subtotal:</h5>
//            </div>
//            <div class="col-6 text-end">
//                <h5 class="text-primary">₹${totalPrice.toLocaleString()}</h5>
//            </div>
//        </div>
//        <div class="row mb-3">
//            <div class="col-6">
//                <h5>Delivery Charges:</h5>
//            </div>
//            <div class="col-6 text-end">
//                <h5 class="text-success">FREE</h5>
//            </div>
//        </div>
//        <hr>
//        <div class="row">
//            <div class="col-6">
//                <h4 class="fw-bold">Total:</h4>
//            </div>
//            <div class="col-6 text-end">
//                <h4 class="text-success fw-bold">₹${totalPrice.toLocaleString()}</h4>
//            </div>
//        </div>
//    `;

//        $('#medicinesList').html(html);

//        // Remove medicine functionality
//        $('.remove-medicine').click(function () {
//            const id = parseInt($(this).data('id'));
//            const med = medicines.find(m => m.id === id);
//            if (med) {
//                if (med.quantity > 1) {
//                    med.quantity -= 1; // reduce quantity
//                } else {
//                    medicines = medicines.filter(m => m.id !== id); // remove if last one
//                }
//            }
//            renderMedicines(medicines); // re-render with updated list
//        });

//        $('.add-medicine').click(function () {
//            const id = parseInt($(this).data('id'));
//            const med = medicines.find(m => m.id === id);
//            if (med) {
//                med.quantity += 1;
//            }
//            renderMedicines(medicines);
//        });
//    }

//    // Handle proceed button
//    $('#proceedBtn').click(function () {

//        const prescriptionFile = $('#prescriptionFile').val();
//        const userDoctor = $('#userDoctor').val();

//        if (!prescriptionFile || !userDoctor) {
//            alert('Please fill all required fields!');
//            return;
//        }

//        // Store data in sessionStorage

//        sessionStorage.setItem('prescriptionFile', $('#prescriptionFile')[0].files[0].name);
//        sessionStorage.setItem('userDoctor', userDoctor);
//        sessionStorage.setItem('notes', $('#notes').val());
//        sessionStorage.setItem('medicines', JSON.stringify(medicines));
//        let prescriptions = JSON.parse(localStorage.getItem("prescriptions")) || [];

//        const newPres = {
//            id: Date.now(),
//            customer: $("#userCustomer").val(),
//            doctor: $("#userDoctor").val(),
//            issued: new Date().toISOString().slice(0, 10),
//            status: "PENDING"
//        };
//        sessionStorage.setItem('currentPrescriptionId', String(newPres.id));
//        prescriptions.push(newPres);

//        localStorage.setItem("prescriptions", JSON.stringify(prescriptions));

//        // Redirect to timer page
//        window.location.href = 'timer.html';
//    });
//    if (!localStorage.getItem("prescriptions")) {
//        localStorage.setItem("prescriptions", JSON.stringify([]));
//    }


//    if (!localStorage.getItem("prescriptions")) {
//        localStorage.setItem("prescriptions", JSON.stringify([]));
//    }
//    let timeRemaining = 30;

//    $(document).ready(function () {
//        // Get data from sessionStorage
//        const medicines = JSON.parse(sessionStorage.getItem('medicines'));
//        const userDoctor = sessionStorage.getItem('userDoctor');
//        const notes = sessionStorage.getItem('notes');

//        // Render blurred medicines background
//        renderBlurredMedicines(medicines);

//        // Render order summary
//        renderOrderSummary(medicines, userDoctor, notes);

//        // Start timer
//        startTimer();
//    });

//    function renderBlurredMedicines(medicineList) {
//        let html = '';
//        medicineList.forEach(medicine => {
//            html += `
//                    <div class="blurred-medicine-card">
//                        <div class="medicine-icon">${medicine.image}</div>
//                        <p class="medicine-name">${medicine.name}</p>
//                    </div>
//                `;
//        });
//        $('#blurredMedicinesList').html(html);
//    }

//    function renderOrderSummary(medicineList, userDoctor, notes) {
//        let html = `
//                <div class="mb-3">
//                    <strong>Doctor Name:</strong>
//                    <p class="text-muted">${userDoctor}</p>
//                </div>
//                <div class="mb-3">
//                    <strong>Items in Order:</strong>
//                    <p class="text-muted">${medicineList.length} medicines</p>
//                </div>
//            `;

//        if (notes) {
//            html += `
//                    <div class="mb-3">
//                        <strong>Notes:</strong>
//                        <p class="text-muted">${notes}</p>
//                    </div>
//                `;
//        }

//        let total = 0;
//        medicineList.forEach(med => {
//            total += med.quantity * med.price;
//        });

//        html += `
//                <div class="border-top pt-3">
//                    <strong>Total Amount:</strong>
//                    <p class="text-success fw-bold">₹${total.toLocaleString()}</p>
//                </div>
//            `;

//        $('#orderSummary').html(html);
//    }

//    function startTimer() {
//        const timerInterval = setInterval(function () {
//            timeRemaining--;

//            // Update timer display
//            $('#timerCount').text(timeRemaining);

//            // Update progress bar
//            const progress = (timeRemaining / 30) * 100;
//            $('#progressBar').css('width', progress + '%');

//            // Change color based on time
//            if (timeRemaining <= 10) {
//                $('#progressBar').removeClass('bg-success').addClass('bg-danger');
//            } else if (timeRemaining <= 15) {
//                $('#progressBar').removeClass('bg-success').addClass('bg-warning');
//            }

//            // Time's up
//            //     if (timeRemaining <= 0) {
//            //         clearInterval(timerInterval);
//            //         completeTimer();
//            //     }
//        }, 1000);
//    }
//    if (!localStorage.getItem("prescriptions")) {
//        localStorage.setItem("prescriptions", JSON.stringify([]));
//    }

//    //----------------------------------------------------
//    // LOAD USER PRESCRIPTIONS
//    //----------------------------------------------------
//    function loadUserPrescriptions() {
//        let prescriptions = JSON.parse(localStorage.getItem("prescriptions")) || [];


//        const tbody = $("#userStatusTable tbody");

//        tbody.empty();

//        if (prescriptions.length === 0) {
//            tbody.append(`<tr><td colspan="4" class="text-center text-muted">No prescriptions uploaded.</td></tr>`);
//            return;
//        }

//        prescriptions.forEach(p => {
//            tbody.append(`
//              <tr>
//                <td>${p.id}</td>
//                <td>${p.doctor}</td>
//                <td>${p.issued}</td>
//                <td><span class="badge bg-${p.status === "VALIDATED" ? "success" : "warning"}">${p.status}</span></td>
//              </tr>
//          `);
//        });


//        const currentId = sessionStorage.getItem('currentPrescriptionId');
//        if (currentId) {
//            const current = prescriptions.find(p => String(p.id) === String(currentId));
//            if (current && current.status === "VALIDATED") {
//                setTimeout(() => window.location.href = '../Medicine/my_order.html', 2000);
//            }


//        }

//    }

//    //----------------------------------------------------
//    // USER UPLOAD PRESCRIPTION
//    //----------------------------------------------------
//    $("#uploadUserPrescriptionForm").on("submit", function (e) {
//        e.preventDefault();

//        let prescriptions = JSON.parse(localStorage.getItem("prescriptions")) || [];

//        const newPres = {
//            id: Date.now(),
//            customer: $("#userCustomer").val(),
//            doctor: $("#userDoctor").val(),
//            issued: new Date().toISOString().slice(0, 10),
//            status: "PENDING"
//        };

//        prescriptions.push(newPres);

//        localStorage.setItem("prescriptions", JSON.stringify(prescriptions));

//        alert("Prescription submitted to pharmacist!");

//        this.reset();
//        loadUserPrescriptions();
//    });

//    loadUserPrescriptions();
//    function completeTimer() {
//        $('#timerCount').text('✓');
//        $('#progressBar').css('width', '100%').removeClass('bg-success bg-warning bg-danger').addClass('bg-success');

//        $('#messageContainer').html(`
//                <div class="alert alert-success">
//                    <i class="bi bi-check-circle"></i> Prescription verified successfully!
//                </div>
//                <p class="mt-3 text-muted">Your order has been confirmed. Redirecting...</p>
//            `);

//        $('#cancelBtn').prop('disabled', true);

//        // Redirect after 3 seconds
//        setTimeout(function () {
//            window.location.href = '../Medicine/my_order.html';
//        }, 3000);
//    }
//    $("#cancelBtn").click(function () {
//        window.location.href = "carted_med.html";
//    });
////const apiBaseUrl = "https://localhost:7225/api/Medicine";
////const token = "@Context.Session.GetString("JWT")";

//// scripts.js (Around line 1086)
//function syncSessionData() {
//    // Access the global object we defined in the View
//    const token = window.AppConfig ? window.AppConfig.token : null;
//    const userId = window.AppConfig ? window.AppConfig.userId : null;

//    if (token && userId) {
//        sessionStorage.setItem("token", token);
//        sessionStorage.setItem("userId", userId);
//    } else {
//        // Fallback: Try to get from existing storage if global config isn't available
//        const existingToken = sessionStorage.getItem("token");
//        if (!existingToken) {
//            console.warn("No active session or token found.");
//        }
//    }
//}

//// Call this function when the script loads
//syncSessionData();
//document.addEventListener("DOMContentLoaded", () => {
//    loadMedicines();
//});

//function resetForm() {
//    document.getElementById("medicineForm").reset();
//    document.getElementById("medId").value = "";
//    document.getElementById("modalTitle").innerText = "Add Medicine";
//}
//// Use the variables passed from the CSHTML

////const token = window.token;
//const token = window.AppConfig.token;
//const userId = window.AppConfig.userId;

//if (token) {
//    sessionStorage.setItem("token", token);
//}

//document.addEventListener("DOMContentLoaded", () => {
//    loadMedicines();
//});

//// IMPORTANT: This was likely why your Add button wasn't clearing correctly
//function resetForm() {
//    document.getElementById("medicineForm").reset();
//    document.getElementById("medId").value = "";
//    document.getElementById("modalTitle").innerText = "Add Medicine";
//}

//document.addEventListener("DOMContentLoaded", function () {
//    const customerId = window.AppConfig.userId;
//    const token = window.AppConfig.token;

//    if (!customerId) {
//        console.error("User not logged in.");
//        return;
//    }

//    // 1. Fetch Cart Details from Backend
//    fetchCart(customerId);

//    // 2. Handle the Proceed Button (Prescription Upload + Order Creation)
//    document.getElementById("proceedBtn").addEventListener("click", async function () {
//        const fileInput = document.getElementById("prescriptionFile");
//        const doctorName = document.getElementById("userDoctor").value;
//        const notes = document.getElementById("notes").value;
//        const customerName = document.getElementById("userCustomer").value;

//        if (!fileInput.files[0] || !doctorName) {
//            alert("Please upload a prescription and enter the doctor's name.");
//            return;
//        }

//        // Prepare FormData for the [FromForm] CreateOrderDto
//        const formData = new FormData();
//        formData.append("CustomerId", customerId);
//        formData.append("DoctorName", doctorName);
//        formData.append("PrescriptionFile", fileInput.files[0]);
//        formData.append("Notes", notes); // Ensure your DTO has this field

//        // Gather items from the cart to send to the order
//        // Note: You might need to fetch the cart items again or keep them in a global array
//        const cartItems = await getCartItemData(customerId);
//        cartItems.forEach((item, index) => {
//            formData.append(`Items[${index}].MedicineId`, item.medicineId);
//            formData.append(`Items[${index}].Quantity`, item.quantity);
//        });

//        try {
//            const response = await fetch('/api/Order', {
//                method: 'POST',
//                headers: { 'Authorization': `Bearer ${token}` },
//                body: formData
//            });

//            if (response.ok) {
//                alert("Order placed successfully!");
//                window.location.href = this.getAttribute("data-url"); // Redirect to timer
//            } else {
//                alert("Failed to create order.");
//            }
//        } catch (error) {
//            console.error("Error:", error);
//        }
//    });
//});

//async function fetchCart(customerId) {
//    try {
//        const response = await fetch(`/api/cart/${customerId}`);
//        const data = await response.json();

//        if (data) {
//            // Update UI elements
//            updateCartUI(data.items, data.totalPrice);
//        }
//    } catch (error) {
//        console.error("Error fetching cart:", error);
//    }
//}

//function updateCartUI(items, total) {
//    // Update individual quantities in the list
//    items.forEach(item => {
//        const qtyElement = document.querySelector(`[data-id="${item.medicineId}"] #qty_${item.medicineId}`);
//        if (qtyElement) qtyElement.innerText = item.quantity;
//    });

//    // Update Totals
//    document.querySelectorAll(".text-primary, .text-success.fw-bold").forEach(el => {
//        if (el.innerText.includes("₹")) {
//            el.innerText = `₹${total.toFixed(2)}`;
//        }
//    });
//}
//$(document).ready(function () {
//    const userId = sessionStorage.getItem("userId");

//    // Add Quantity (+)
//    $(document).on('click', '.add-medicine', function () {
//        const medicineId = $(this).data('id');
//        updateCartQuantity(medicineId, 1);
//    });

//    // Remove Quantity (-)
//    $(document).on('click', '.remove-medicine', function () {
//        const medicineId = $(this).data('id');
//        // If current qty is 1, you might want to call the Delete endpoint instead
//        updateCartQuantity(medicineId, -1);
//    });

//    function updateCartQuantity(medId, change) {
//        // Call your AddToCart API with the change (+1 or -1)
//        $.ajax({
//            url: `/api/cart/add?customerId=${userId}&medicineId=${medId}&quantity=${change}`,
//            type: 'POST',
//            success: function () {
//                // After successful DB update, refresh the page or update DOM elements
//                location.reload();
//            },
//            error: function (err) {
//                console.error("Error updating cart", err);
//            }
//        });
//    }
//});
//// Check if apiBaseUrl is already defined by another script to prevent SyntaxErrors

//    // 4. Handle Proceed Button
//    $('#proceedBtn').on('click', function () {
//        const doctor = $('#userDoctor').val();
//        const customer = $('#userCustomer').val();
//        const file = $('#prescriptionFile').val();

//        if (!doctor || !customer || !file) {
//            alert("Please fill in all fields and upload a prescription.");
//            return;
//        }

//        // Save metadata for the next validation step
//        sessionStorage.setItem('temp_doctor', doctor);
//        sessionStorage.setItem('temp_customer', customer);

//        window.location.href = "/Prescription/Validation";
//    });
