//let pharmacists = JSON.parse(localStorage.getItem('pharmacists')) || [];
////let payments = JSON.parse(localStorage.getItem('paymentData')) || [];
//let editingPharmacistId = null;
//let editingUserId = null;
//let chart = null;
//console.log("Js loaded");
//// Navigation
//$(document).on('click', '.nav-link', function () {
//    const section = $(this).data('section');
//    $('.nav-link').removeClass('active');
//    $(this).addClass('active');


//    if (section === 'analytics') {
//        setTimeout(initChart, 100);
//    }
//});

//// Load and display data on page load
//$(document).ready(function () {
//    loadPharmacists();
//    // loadUsers();
//    syncPaymentData();
//    updateDashboard();
//});

//function syncPaymentData() {
//    payments = JSON.parse(localStorage.getItem('payments')) || [];
//    loadPayments();
//    updateDashboard();
//}

//// Load Pharmacists

//function loadPharmacists() {
//    $.get('/Pharmacist/GetAll', function (data) {

//        const tbody = $('#pharmacistTableBody');
//        tbody.empty();

//        data.forEach(p => {
//            const row = `
//<tr>
//<td>${p.name}</td>
//<td>${p.specialization}</td>
//<td>${p.phone}</td>
//<td>${p.email}</td>
//<td>
//<span class="status-badge status-${p.availability === 'Active' ? 'active' : 'inactive'}">
//                            ${p.availability}
//</span>
//</td>
//<td>
//<button class="btn btn-warning btn-sm">Edit</button>
//<button class="btn btn-danger btn-sm">Delete</button>
//</td>
//</tr>
//            `;
//            tbody.append(row);
//        });
//    });
//}


//// Load Payments
//function loadPayments() {

//    //const paymentData = [
//    //    {
//    //        orderId: "ORD-1001",
//    //        customerName: "Amit Kumar",
//    //        email: "amit@example.com",
//    //        phone: "9876543210",
//    //        productType: "Tablet",
//    //        amount: 250,
//    //        paymentMethod: "UPI",
//    //        date: "2025-01-10"
//    //    },
//    //    {
//    //        orderId: "ORD-1002",
//    //        customerName: "Sneha Roy",
//    //        email: "sneha@example.com",
//    //        phone: "9123456780",
//    //        productType: "Syrup",
//    //        amount: 180,
//    //        paymentMethod: "Cash",
//    //        date: "2025-02-14"
//    //    },
//    //    {
//    //        orderId: "ORD-1003",
//    //        customerName: "Rohan Sharma",
//    //        email: "rohan@example.com",
//    //        phone: "9988776655",
//    //        productType: "Capsule",
//    //        amount: 320,
//    //        paymentMethod: "Card",
//    //        date: "2025-03-02"
//    //    },
//    //    {
//    //        orderId: "ORD-1004",
//    //        customerName: "Priya Singh",
//    //        email: "priya@example.com",
//    //        phone: "9001122334",
//    //        productType: "Injection",
//    //        amount: 500,
//    //        paymentMethod: "UPI",
//    //        date: "2025-03-20"
//    //    }
//    //];


//    const tbody = $('#paymentTableBody');
//    tbody.empty();

//    if (paymentData.length === 0) {
//        tbody.append('<tr><td colspan="8" class="text-center text-muted">No payments yet. Payments from user website will appear here.</td></tr>');
//        return;
//    }

//    paymentData.forEach(p => {

//        console.log("payment data:", p);
//        const row = `
//<tr>
//<td>#${p.orderId}</td>
//<td>${p.customerName}</td>
//<td>${p.email}</td>
//<td>${p.phone}</td>
//<td>${p.productType}</td>
//<td><span class="rupee-symbol">₹</span>${p.amount}</td>
//<td>${p.paymentMethod}</td>
//<td>${new Date(p.date).toLocaleDateString()}</td>
//<td><span class="status-badge status-active">Completed</span></td>
//</tr>
//                `;
//        tbody.append(row);
//    });
//}

//// Save Pharmacist


//function savePharmaciist() {

//    const pharmacist = {
//        name: $('#pharmacistName').val(),
//        email: $('#pharmacistEmail').val(),
//        password: $('#pharmacistPassword').val(),
//        specialization: $('#pharmacistSpecialization').val(),
//        phone: $('#pharmacistPhone').val(),
//        availability: $('#pharmacistStatus').val()
//    };

//    $.ajax({
//        url: '/Pharmacist/Create',
//        type: 'POST',
//        contentType: 'application/json',
//        data: JSON.stringify(pharmacist),
//        success: function () {
//            alert('Pharmacist saved successfully');

//            $('#pharmacistForm')[0].reset();
//            const modal = bootstrap.Modal.getInstance(
//                document.getElementById('pharmacistModal'));
//            modal.hide();

//            loadPharmacists();
//            updateDashboard();
//        },
//        error: function () {
//            alert('Error saving pharmacist');
//        }
//    });
//}
//// Edit Pharmacist

//function editPharmaciist(id) {
//    const pharmacist = pharmacists.find(p => p.id === id);
//    if (pharmacist) {
//        // Populate basic fields
//        $('#pharmacistName').val(pharmacist.name);
//        $('#pharmacistSpecialization').val(pharmacist.specialization);
//        $('#pharmacistPhone').val(pharmacist.phone);
//        $('#pharmacistStatus').val(pharmacist.status);

//        // NEW: Populate email
//        $('#pharmacistEmail').val(pharmacist.email || '');

//        // NEW: Handle password — DO NOT prefill existing password
//        // Leave it blank so the user can optionally set a new one
//        $('#pharmacistPassword').val('');

//        // Track the editing ID
//        editingPharmacistId = id;

//        // Show modal
//        new bootstrap.Modal(document.getElementById('pharmacistModal')).show();
//    }
//}


//// Delete Pharmacist
//function deletePharmaciist(id) {
//    if (confirm('Are you sure?')) {
//        pharmacists = pharmacists.filter(p => p.id !== id);
//        localStorage.setItem('pharmacists', JSON.stringify(pharmacists));
//        loadPharmacists();
//        updateDashboard();
//    }
//}


//// Update Dashboard Stats
//function updateDashboard() {
//    //$('#totalUsers').text(users.length);
//    //$('#totalPayments').text(payments.length);
//    $('#totalPharmacists').text(pharmacists.filter(p => p.status === 'Active').length);


//    const totalRevenue = 8000;
//    $('#totalRevenue').text(totalRevenue.toFixed(2));
//    $('#analyticsRevenue').text(totalRevenue.toFixed(2));

//    const avgTransaction = 1 * (totalRevenue / 4).toFixed(2);
//    $('#avgTransaction').text(avgTransaction);
//}

//// CLEAR LOGIN DATA AND REDIRECT

//// Initialize Chart
//function initChart() {
//    if (chart) chart.destroy();

//    const ctx = document.getElementById('salesChart');
//    if (!ctx) return;

//    const productCounts = {
//        'Tablets': Math.floor(Math.random() * 100) + 20,
//        'Syrups': Math.floor(Math.random() * 80) + 10,
//        'Injections': Math.floor(Math.random() * 60) + 5
//    };

//    chart = new Chart(ctx, {
//        type: 'doughnut',
//        data: {
//            labels: Object.keys(productCounts),
//            datasets: [{
//                data: Object.values(productCounts),
//                backgroundColor: ['#3498db', '#e74c3c', '#f39c12'],
//                borderColor: '#fff',
//                borderWidth: 2
//            }]
//        },
//        options: {
//            responsive: true,
//            plugins: {
//                legend: {
//                    position: 'bottom'
//                }
//            }
//        }
//    });
//}

let pharmacists = JSON.parse(localStorage.getItem('pharmacists')) || [];
//let payments = JSON.parse(localStorage.getItem('paymentData')) || [];
let editingPharmacistId = null;
let editingUserId = null;
let chart = null;
console.log("Js loaded");
// Navigation
$(document).on('click', '.nav-link', function () {
    const section = $(this).data('section');
    $('.nav-link').removeClass('active');
    $(this).addClass('active');


    if (section === 'analytics') {
        setTimeout(initChart, 100);
    }
});
// Load and display data on page load
$(document).ready(function () {
    loadPharmacists();
    // loadUsers();
    syncPaymentData();
    updateDashboard();
});
function syncPaymentData() {
    payments = JSON.parse(localStorage.getItem('payments')) || [];
    loadPayments();
    updateDashboard();
}
// Load Pharmacists
function loadPharmacists() {
    $.get('/Pharmacist/GetAll', function (data) {
        const tbody = $('#pharmacistTableBody');
        tbody.empty();
        data.forEach(p => {
            const row = `
<tr>
<td>${p.name}</td>
<td>${p.specialization}</td>
<td>${p.phone}</td>
<td>${p.email}</td>
<td>
<span class="status-badge status-${p.availability === 'Active' ? 'active' : 'inactive'}">
                            ${p.availability}
</span>
</td>
<td>
<button class="btn btn-warning btn-sm">Edit</button>
<button class="btn btn-danger btn-sm">Delete</button>
</td>
</tr>
            `;
            tbody.append(row);
        });
    });
}

// Load Payments
function loadPayments() {
    // Fallback to empty array if payments is undefined/null
    const dataToRender = payments || [];

    const tbody = $('#paymentTableBody');
    tbody.empty();

    if (dataToRender.length === 0) {
        tbody.append('<tr><td colspan="9" class="text-center text-muted">No payments yet. Payments from user website will appear here.</td></tr>');
        return;
    }

    dataToRender.forEach(p => {
        const row = `
            <tr>
                <td>#${p.orderId}</td>
                <td>${p.customerName}</td>
                <td>${p.email}</td>
                <td>${p.phone}</td>
                <td>${p.productType}</td>
                <td><span class="rupee-symbol">₹</span>${p.amount}</td>
                <td>${p.paymentMethod}</td>
                <td>${new Date(p.date).toLocaleDateString()}</td>
                <td><span class="status-badge status-active">Completed</span></td>
            </tr>`;
        tbody.append(row);
    });
}
// Save Pharmacist

function savePharmaciist() {
    const pharmacist = {
        name: $('#pharmacistName').val(),
        email: $('#pharmacistEmail').val(),
        password: $('#pharmacistPassword').val(),
        specialization: $('#pharmacistSpecialization').val(),
        phone: $('#pharmacistPhone').val(),
        availability: $('#pharmacistStatus').val()
    };
    $.ajax({
        url: '/Pharmacist/Create',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(pharmacist),
        success: function () {
            alert('Pharmacist saved successfully');
            $('#pharmacistForm')[0].reset();
            const modal = bootstrap.Modal.getInstance(
                document.getElementById('pharmacistModal'));
            modal.hide();
            loadPharmacists();
            updateDashboard();
        },
        error: function () {
            alert('Error saving pharmacist');
        }
    });
}
// Edit Pharmacist
function editPharmaciist(id) {
    const pharmacist = pharmacists.find(p => p.id === id);
    if (pharmacist) {
        // Populate basic fields
        $('#pharmacistName').val(pharmacist.name);
        $('#pharmacistSpecialization').val(pharmacist.specialization);
        $('#pharmacistPhone').val(pharmacist.phone);
        $('#pharmacistStatus').val(pharmacist.status);
        // NEW: Populate email
        $('#pharmacistEmail').val(pharmacist.email || '');
        // NEW: Handle password — DO NOT prefill existing password
        // Leave it blank so the user can optionally set a new one
        $('#pharmacistPassword').val('');
        // Track the editing ID
        editingPharmacistId = id;
        // Show modal
        new bootstrap.Modal(document.getElementById('pharmacistModal')).show();
    }
}

// Delete Pharmacist
function deletePharmaciist(id) {
    if (confirm('Are you sure?')) {
        pharmacists = pharmacists.filter(p => p.id !== id);
        localStorage.setItem('pharmacists', JSON.stringify(pharmacists));
        loadPharmacists();
        updateDashboard();
    }
}

// Update Dashboard Stats
function updateDashboard() {
    //$('#totalUsers').text(users.length);
    //$('#totalPayments').text(payments.length);
    $('#totalPharmacists').text(pharmacists.filter(p => p.status === 'Active').length);

    const totalRevenue = 8000;
    $('#totalRevenue').text(totalRevenue.toFixed(2));
    $('#analyticsRevenue').text(totalRevenue.toFixed(2));
    const avgTransaction = 1 * (totalRevenue / 4).toFixed(2);
    $('#avgTransaction').text(avgTransaction);
}
// CLEAR LOGIN DATA AND REDIRECT
// Initialize Chart
function initChart() {
    if (chart) chart.destroy();
    const ctx = document.getElementById('salesChart');
    if (!ctx) return;
    const productCounts = {
        'Tablets': Math.floor(Math.random() * 100) + 20,
        'Syrups': Math.floor(Math.random() * 80) + 10,
        'Injections': Math.floor(Math.random() * 60) + 5
    };
    chart = new Chart(ctx, {
        type: 'doughnut',
        data: {
            labels: Object.keys(productCounts),
            datasets: [{
                data: Object.values(productCounts),
                backgroundColor: ['#3498db', '#e74c3c', '#f39c12'],
                borderColor: '#fff',
                borderWidth: 2
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: {
                    position: 'bottom'
                }
            }
        }
    });
}