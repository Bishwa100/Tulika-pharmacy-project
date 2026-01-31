//// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification

//// for details on configuring this project to bundle and minify static web assets.

//// Write your JavaScript code.

//let users = []; // ArrayList simulation

//function showSignup() {

//    $("#loginPage").hide();

//    $("#signupPage").show();

//    $("#forgotPage").hide();

//}

//function showLogin() {

//    document.getElementById('signupPage').style.display = 'none';

//    document.getElementById('forgotPage').style.display = 'none';

//    document.getElementById('loginPage').style.display = 'block';

//}

//function showForgot() {

//    document.getElementById('loginPage').style.display = 'none';

//    document.getElementById('signupPage').style.display = 'none';

//    document.getElementById('forgotPage').style.display = 'block';

//}

//// PASSWORD VALIDATION FUNCTION

//function validatePassword(pass) {

//    const regex = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$/;

//    return regex.test(pass);

//}

//$(document).ready(function () {

//    // After successful registration

//    if ($("#forceLogin").val()) {

//        showLogin();

//    }

//});

//function signupUser() {

//    let name = document.getElementById('signupName').value.trim();

//    let email = document.getElementById('signupEmail').value.trim();

//    let pass = document.getElementById('signupPass').value.trim();

//    // Empty field validation

//    if (name === '' || email === '' || pass === '') {

//        document.getElementById('signupMsg').innerHTML = "All fields are required to proceed!";

//        return;

//    }

//    // PASSWORD RULE VALIDATION

//    if (!validatePassword(pass)) {

//        document.getElementById('signupMsg').innerHTML =

//            "Password must be at least 8 characters with uppercase, lowercase, number & special character!";

//        return;

//    }

//    // EMAIL UNIQUENESS CHECK

//    let emailExists = users.some(u => u.email === email);

//    if (emailExists) {

//        document.getElementById('signupMsg').innerHTML = "Email ID is already registered!";

//        return;

//    }

//    // STORE USER

//    users.push({ name: name, email: email, password: pass });

//    document.getElementById('signupMsg').innerHTML = "Account created successfully! Redirecting...";

//    setTimeout(() => {

//        showLogin();

//    }, 1200);

//}

//function login() {

//    const email = document.getElementById("loginEmail").value;

//    const password = document.getElementById("loginPass").value;

//    fetch("https://localhost:7225/api/Auth/Login", {

//        method: "POST",

//        headers: { "Content-Type": "application/json" },

//        body: JSON.stringify({ email, password })

//    })

//        .then(res => {

//            if (!res.ok) throw new Error("Login failed");

//            return res.json();

//        })

//        .then(data => {

//            // --- ADD THESE LINES ---

//            // We use || to handle both camelCase (userId) and PascalCase (UserId)

//            const token = data.jwtToken || data.JwtToken;

//            const userId = data.userId || data.UserId;

//            if (token) sessionStorage.setItem("token", token);

//            if (userId) sessionStorage.setItem("userId", userId);

//            console.log("Session Storage Updated: ", userId);

//            alert("Login successful as " + (data.role || data.Role));

//            window.location.href = "/Home/Index";

//        })

//        .catch(err => alert(err.message));

//}

//function resetPassword() {

//    let email = document.getElementById('forgotEmail').value.trim();

//    let newPassword = document.getElementById('newPass').value.trim();

//    let user = users.find(u => u.email === email);

//    if (!user) {

//        document.getElementById('forgotMsg').innerHTML = "Email not found!";

//        return;

//    }

//    // Password validation on reset

//    if (!validatePassword(newPassword)) {

//        document.getElementById('forgotMsg').innerHTML =

//            "Password must be at least 8 characters with uppercase, lowercase, number & special character!";

//        return;

//    }

//    user.password = newPassword;

//    document.getElementById('forgotMsg').innerHTML = "Password updated successfully!";

//    setTimeout(() => {

//        showLogin();

//    }, 1200);

//}

//let cartCount = 0;

//let medicines = [

//    { id: 1, name: "Paracetamol 650mg", category: "Tablet", price: 120, stock: 50, expiryDate: "12/12/2025", imageUrl: "../images/paracetamol.webp" },

//    { id: 2, name: "Aspirin 500mg", category: "Tablet", price: 150, stock: 50, expiryDate: "12/12/2025", imageUrl: "../images/aspirin.webp" },

//    { id: 3, name: "Amoxicillin 250mg", category: "Tablet", price: 280, stock: 40, expiryDate: "20/12/2025", imageUrl: "../images/amoxicillin.webp" },

//    { id: 4, name: "Cough Syrup", category: "Syrup", price: 180, stock: 25, expiryDate: "25/12/2025", imageUrl: "../images/cough_syrup.jpg" },

//    { id: 5, name: "Vitamin Injection", category: "Injection", price: 250, stock: 10, expiryDate: "30/12/2025", imageUrl: "../images/Vitamin-Injections.webp" },

//    { id: 6, name: "Pain Relief Syrup", category: "Syrup", price: 150, stock: 18, expiryDate: "31/12/2025", imageUrl: "../images/Pain-Relief-Syrup.jpg" }

//];

//// Quantity storage

//let quantities = {};

//// Filter logic

//function loadMedicines(filter = "ALL") {

//    $(".medicine-card").each(function () {

//        let category = $(this).data("category");

//        if (filter === "ALL" || category === filter) {

//            $(this).show();

//        } else {

//            $(this).hide();

//        }

//    });

//}

//// Plus button

//$(document).on("click", ".plusBtn", function () {

//    let id = $(this).data("id");

//    console.log("PLUS clicked for ID:", id);

//    if (id === undefined) return;

//    quantities[id] = (quantities[id] || 0) + 1;

//    $("#qty_" + id).text(quantities[id]);

//});

//$(document).on("click", ".minusBtn", function () {

//    let id = $(this).data("id");

//    console.log("MINUS clicked for ID:", id);

//    if (id === undefined) return;

//    if (quantities[id] > 0) {

//        quantities[id]--;

//    }

//    $("#qty_" + id).text(quantities[id] || 0);

//});

//loadMedicines();

//$("#filterCategory").change(function () {

//    loadMedicines($(this).val());

//});


//$("#goToCart").click(function () {

//    window.location.href = $(this).data("url");

//});

//var activeOrders = [

//    { medicine: "Paracetamol 650mg 💊", price: 120, quantity: 1, delivery: "30 Dec 2025 🚚" },

//    { medicine: "Aspirin 500mg 💊", price: 150, quantity: 1, delivery: "1 Jan 2026 🚚" },

//    { medicine: "Vitamin Injection", price: 250, quantity: 2, delivery: "1 Jan 2026 🚚" }

//];

//// Order history

//var historyOrders = [

//    { medicine: "Cough Syrup 100ml 🧴", price: 90, quantity: 1, status: "Delivered ✅", delivered: "01 Dec 2025" },

//    { medicine: "Iron Tablets 💊", price: 200, quantity: 2, status: "Delivered ✅", delivered: "28 Nov 2025" },

//    { medicine: "Calcium Supplement 🦴", price: 180, quantity: 1, status: "Canceled ❌", delivered: "-" }

//];




//$(document).ready(function () {

//    var activeHTML = "";

//    activeOrders.forEach(function (order) {

//        activeHTML += `
//<tr>
//<td>${order.medicine}</td>
//<td>${order.price}</td>
//<td>${order.quantity}</td>
//<td>${order.delivery}</td>
//</tr>

//      `;

//    });

//    $("#orderTable").html(activeHTML);

//    var historyHTML = "";

//    historyOrders.forEach(function (order) {

//        historyHTML += `
//<tr>
//<td>${order.medicine}</td>
//<td>${order.price}</td>
//<td>${order.quantity}</td>
//<td>${order.status}</td>
//<td>${order.delivered}</td>
//</tr>

//      `;

//    });

//    $("#historyTable").html(historyHTML);


//    // Payment button functionality with Toast

//    let redirectUrl = null; // GLOBAL for toast callback

//    $("#payBtn").click(function () {

//        // ✅ 1. Capture redirect URL ONCE from button

//        redirectUrl = $(this).data("url");

//        if (!redirectUrl) {

//            console.error("Redirect URL is missing");

//            return;

//        }

//        // 2. Calculate total

//        let total = 0;

//        activeOrders.forEach(function (order) {

//            total += order.price * order.quantity;

//        });

//        $("#toastMessage").text("Proceeding to payment for " + user + ". Total Amount: ₹" + total);

//        // 3. Create toast WITH auto-hide

//        const toastEl = document.getElementById("paymentToast");

//        const toast = new bootstrap.Toast(toastEl, {

//            autohide: true,

//            delay: 2000

//        });

//        toast.show();

//    });

//    // ✅ 4. Redirect AFTER toast hides

//    // New Fixed Code

//    const toastElement = document.getElementById("paymentToast");

//    if (toastElement) { // Only add listener if the element exists

//        toastElement.addEventListener("hidden.bs.toast", function () {

//            if (redirectUrl) {

//                window.location.href = redirectUrl;

//            }

//        });

//    }

//});

//let cart = [

//    { id: 1, name: 'Paracetamol 500mg', qty: 1, price: 120.00 },

//    { id: 2, name: 'Cough Syrup 100ml', qty: 1, price: 150.00 },

//    { id: 3, name: 'Vitamin D 60pcs', qty: 2, price: 250.00 }

//];

//let orderHistory = [

//    { id: 'ORD1001', date: '2025-11-20', amount: 340.00, items: ['Paracetamol 500mg'], showAdd: false },

//    { id: 'ORD1002', date: '2025-11-25', amount: 150.00, items: ['Cough Syrup 100ml'], showAdd: false },

//    { id: 'ORD1003', date: '2025-12-09', amount: 457.52, items: ['Vitamin D 60pcs'], showAdd: false }

//];

//const DISCOUNT_PERCENT = 5;

//const GST_PERCENT = 12;

//function currency(x) { return Number(x).toFixed(2); }

//function updateCustomerDetails(name, phone, address) {

//    $('#cust-name').text(name);

//    $('#cust-phone').text(phone);

//    $('#cust-address').text(address);

//    $('#customer-section').show();

//}

//function saveCustomerDetails(name, phone, address) {

//    localStorage.setItem('customer', JSON.stringify({ name, phone, address }));

//}

//function loadCustomerDetails() {

//    const c = JSON.parse(localStorage.getItem('customer'));

//    if (c) { updateCustomerDetails(c.name, c.phone, c.address); }

//}

//function showAlert(msg, type = 'success', ms = 2200) {

//    const $a = $(`<div class="alert alert-${type} alert-dismissible fade show" role="alert" style="min-width:300px;">${msg}<button type="button" class="btn-close" data-bs-dismiss="alert"></button></div>`);

//    $('#alertArea').append($a); setTimeout(() => { $a.alert('close'); }, ms);

//}

//function renderCart() {

//    const $tbody = $('#cart-table tbody').empty(); let subtotal = 0;

//    cart.forEach(item => {

//        const total = item.qty * item.price; subtotal += total;

//        $tbody.append(`<tr data-id="${item.id}"><td>${item.name}</td>
//<td><input class="form-control form-control-sm qty-input" type="number" min="1" value="${item.qty}"></td>
//<td>₹ ${currency(item.price)}</td><td class="item-total">₹ ${currency(total)}</td>
//<td><button class="btn btn-sm btn-outline-danger remove-item">Remove</button></td>
//</tr>`);

//    });

//    $('#cart-count').text(cart.length + ' items');

//    updateSummary(subtotal);

//}

//function updateSummary(subtotal) {

//    const discount = (subtotal * DISCOUNT_PERCENT) / 100; const gst = ((subtotal - discount) * GST_PERCENT) / 100; const total = subtotal - discount + gst;

//    $('#summary-sub').text(currency(subtotal)); $('#summary-dis').text(currency(discount)); $('#summary-gst').text(currency(gst)); $('#summary-total').text(currency(total));

//    $('#modal-sub').text(currency(subtotal)); $('#modal-dis').text(currency(discount)); $('#modal-gst').text(currency(gst)); $('#modal-total').text(currency(total));

//}

//function renderOrderHistory() {

//    const $wrap = $('#order-history').empty();

//    orderHistory.forEach(o => {

//        const addBtn = o.showAdd ? '<button class="btn btn-sm btn-outline-success">Add</button>' : '';

//        $wrap.append(`<div class="history-item"><div><strong>${o.id}</strong> - ₹ ${currency(o.amount)}</div>${addBtn}</div>`);

//    });

//}

//$(function () {

//    loadCustomerDetails(); renderCart(); renderOrderHistory();

//    $('#cart-table').on('change', '.qty-input', function () {

//        const $tr = $(this).closest('tr'); const id = Number($tr.data('id')); const item = cart.find(c => c.id === id); const newQty = Number($(this).val());

//        if (item && newQty >= 1) { item.qty = newQty; } renderCart();

//    });

//    $('#cart-table').on('click', '.remove-item', function () {

//        const id = Number($(this).closest('tr').data('id')); cart = cart.filter(c => c.id !== id); renderCart();

//    });

//    $('#pay-now').on('click', function () {

//        if (cart.length === 0) { showAlert('Cart is empty', 'warning'); return; }

//        const modal = new bootstrap.Modal(document.getElementById('paymentModal')); modal.show();

//    });

//    $('#confirm-pay').on('click', function () {

//        const total = Number($('#summary-total').text()); const method = $('input[name=payMethod]:checked').val() || 'N/A';

//        const orderId = 'ORD' + (1000 + orderHistory.length + 1);

//        orderHistory.push({ id: orderId, date: new Date().toISOString().split('T')[0], amount: total, items: cart.map(c => c.name), showAdd: true });

//        renderOrderHistory();

//        // DYNAMIC SUCCESS SECTION

//        const name = $('#billing-name').val(); const phone = $('#billing-phone').val(); const address = $('#billing-address').val();

//        updateCustomerDetails(name, phone, address); saveCustomerDetails(name, phone, address);

//        const $success = $(`
//<div id="success" class="d-flex flex-column text-center mt-5">
//<div class="success-card mx-auto" style="max-width:620px;">
//<div class="success-tick">✔</div>
//<h4 class="mb-2">Payment Successful</h4>
//<p class="text-muted mb-3">Thank you. Your order has been placed and a confirmation email has been sent.</p>
//<div class="text-start">
//<p class="mb-1"><strong>Order ID:</strong> ${orderId}</p>
//<p class="mb-1"><strong>Paid Amount:</strong> ₹ ${currency(total)}</p>
//<p class="mb-1"><strong>Payment Method:</strong> ${method}</p>
//</div>
//<div class="mt-3">
//<a href="#" class="btn btn-outline-primary" id="new-order">Back to Billing</a>
//</div>
//</div>
//</div>`);

//        $('#success-container').html($success); $('#main-content').hide();

//        cart = []; renderCart(); $('#paymentModal').modal('hide');

//        // Back to billing

//        $('#new-order').on('click', function (e) { e.preventDefault(); $('#success-container').empty(); $('#main-content').show(); });

//    });

//    $('#print-page').on('click', function () { window.print(); });

//});

//if (!localStorage.getItem("prescriptions")) {

//    localStorage.setItem("prescriptions", JSON.stringify([]));

//}

//// Format currency

//function formatCurrency(amount) {

//    return new Intl.NumberFormat('en-IN', {

//        style: 'currency',

//        currency: 'INR'

//    }).format(amount);

//}

//// Validate file size

//function validateFileSize(file, maxSizeMB = 5) {

//    const maxSizeBytes = maxSizeMB * 1024 * 1024;

//    return file.size <= maxSizeBytes;

//}

//// Validate file type

//function validateFileType(file, allowedTypes = ['application/pdf', 'image/jpeg', 'image/png', 'image/jpg']) {

//    return allowedTypes.includes(file.type);

//}
//function showToast(message, type = 'info') {

//    const toastHTML = `
//<div class="toast align-items-center text-white bg-${type === 'error' ? 'danger' : type === 'success' ? 'success' : 'info'}" role="alert">
//<div class="d-flex">
//<div class="toast-body">

//                    ${message}
//</div>
//<button type="button" class="btn-close btn-close-white" data-bs-dismiss="toast"></button>
//</div>
//</div>

//    `;

//    const toastContainer = document.createElement('div');

//    toastContainer.className = 'position-fixed bottom-0 end-0 p-3';

//    toastContainer.style.zIndex = '11';

//    toastContainer.innerHTML = toastHTML;

//    document.body.appendChild(toastContainer);

//    const bootstrap = window.bootstrap;

//    const toast = new bootstrap.Toast(toastContainer.querySelector('.toast'));

//    toast.show();

//    setTimeout(() => document.body.removeChild(toastContainer), 5000);

//}

//// Smooth scroll

//function smoothScroll(selector) {

//    const element = document.querySelector(selector);

//    if (element) {

//        element.scrollTo({ top: 0, behavior: 'smooth' });

//    }

//}

//// Log for debugging

//function logDebug(message, data = null) {

//    if (data) {

//        console.log(`[Pharma] ${message}:`, data);

//    } else {

//        console.log(`[Pharma] ${message}`);

//    }

//}

//// Initialize page

//document.addEventListener('DOMContentLoaded', function () {

//    logDebug('Pharma system initialized');

//});

//let medi = [

//    {

//        id: 1,

//        name: "Aspirin 500mg",

//        brand: "Bayer",

//        quantity: 1,

//        price: 150,

//        image: "../images/aspirin.webp"

//    },

//    {

//        id: 2,

//        name: "Paracetamol 650mg",

//        brand: "Calpol",

//        quantity: 1,

//        price: 120,

//        image: "../images/paracetamol.webp"

//    },

//    {

//        id: 3,

//        name: "Amoxicillin 250mg",

//        brand: "Augmentin",

//        quantity: 1,

//        price: 140,

//        image: "../images/amoxicillin.webp"

//    },

//    {

//        id: 4,

//        name: "Cough Syrup",

//        brand: "Nature's Gift",

//        quantity: 1,

//        price: 180,

//        image: "../images/cough-syrup.webp"

//    },

//    {

//        id: 5,

//        name: "Vitamin Injection",

//        brand: "HealthPlus",

//        quantity: 2,

//        price: 250,

//        image: "../images/Vitamin-Injections.webp"

//    }

//];

//// Render medicines on page load

//if (!localStorage.getItem("prescriptions")) {

//    localStorage.setItem("prescriptions", JSON.stringify([]));

//}

//$(document).ready(function () {

//    // Plus button

//    $(document).on("click", "#add-medicine", function () {

//        let id = $(this).data("id");

//        console.log("PLUS clicked for ID:", id);

//        if (id === undefined) return;

//        quantities[id] = (quantities[id] || 0) + 1;

//        $("#qty-" + id).text(quantities[id]);

//    });

//    $(document).on("click", "#remove-medicine", function () {

//        let id = $(this).data("id");

//        console.log("MINUS clicked for ID:", id);

//        if (id === undefined) return;

//        if (quantities[id] > 0) {

//            quantities[id]--;

//        }

//        $("#qty-" + id).text(quantities[id] || 0);

//    });

//});

//// Handle proceed button

//$('#proceedBtn').click(function () {

//    const prescriptionFile = $('#prescriptionFile').val();

//    const userDoctor = $('#userDoctor').val();

//    if (!prescriptionFile || !userDoctor) {

//        alert('Please fill all required fields!');

//        return;

//    }

//    // Store data in sessionStorage

//    sessionStorage.setItem('prescriptionFile', $('#prescriptionFile')[0].files[0].name);

//    sessionStorage.setItem('userDoctor', userDoctor);

//    sessionStorage.setItem('notes', $('#notes').val());

//    sessionStorage.setItem('medi', JSON.stringify(medi));

//    let prescriptions = JSON.parse(localStorage.getItem("prescriptions")) || [];

//    const newPres = {

//        id: Date.now(),

//        customer: $("#userCustomer").val(),

//        doctor: $("#userDoctor").val(),

//        issued: new Date().toISOString().slice(0, 10),

//        status: "PENDING"

//    };

//    prescriptions.push(newPres);

//    localStorage.setItem("prescriptions", JSON.stringify(prescriptions));

//    // Redirect to timer page

//    window.location.href = $(this).data("url");

//});

//if (!localStorage.getItem("prescriptions")) {

//    localStorage.setItem("prescriptions", JSON.stringify([]));

//}


//if (!localStorage.getItem("prescriptions")) {

//    localStorage.setItem("prescriptions", JSON.stringify([]));

//}

//let timeRemaining = 30;

//$(document).ready(function () {

//    const mediRaw = sessionStorage.getItem('medi');

//    const userDoctor = sessionStorage.getItem('userDoctor');

//    const notes = sessionStorage.getItem('notes');

//    // Only run if we are actually on the timer/summary page

//    if ($('#orderSummary').length > 0) {

//        const medi = mediRaw ? JSON.parse(mediRaw) : [];

//        renderBlurredMedicines(medi);

//        renderOrderSummary(medi, userDoctor, notes);

//        startTimer();

//    }

//});

//function renderBlurredMedicines(medicineList) {

//    // FIX: If medicineList is null or undefined, stop here

//    if (!medicineList || !Array.isArray(medicineList)) {

//        console.warn("No medicines found to render blurred background.");

//        return;

//    }

//    let html = '';

//    medicineList.forEach(medicine => {

//        html += `
//<div class="blurred-medicine-card">
//<div class="medicine-icon">${medicine.image || ''}</div>
//<p class="medicine-name">${medicine.name}</p>
//</div>

//        `;

//    });

//    $('#blurredMedicinesList').html(html);

//}

//function renderOrderSummary(medicineList, userDoctor, notes) {

//    let html = `
//<div class="mb-3">
//<strong>Doctor Name:</strong>
//<p class="text-muted">${userDoctor}</p>
//</div>
//<div class="mb-3">
//<strong>Items in Order:</strong>
//<p class="text-muted">${medicineList.length} medi</p>
//</div>

//            `;

//    if (notes) {

//        html += `
//<div class="mb-3">
//<strong>Notes:</strong>
//<p class="text-muted">${notes}</p>
//</div>

//                `;

//    }

//    let total = 0;

//    medicineList.forEach(med => {

//        total += med.quantity * med.price;

//    });

//    html += `
//<div class="border-top pt-3">
//<strong>Total Amount:</strong>
//<p class="text-success fw-bold">₹${total.toLocaleString()}</p>
//</div>

//            `;

//    $('#orderSummary').html(html);

//}

//function startTimer() {

//    const timerInterval = setInterval(function () {

//        timeRemaining--;

//        // Update timer display

//        $('#timerCount').text(timeRemaining);

//        // Update progress bar

//        const progress = (timeRemaining / 30) * 100;

//        $('#progressBar').css('width', progress + '%');

//        // Change color based on time

//        if (timeRemaining <= 10) {

//            $('#progressBar').removeClass('bg-success').addClass('bg-danger');

//        } else if (timeRemaining <= 15) {

//            $('#progressBar').removeClass('bg-success').addClass('bg-warning');

//        }

//        // Time's up

//        //     if (timeRemaining <= 0) {

//        //         clearInterval(timerInterval);

//        //         completeTimer();

//        //     }

//    }, 1000);

//}

//if (!localStorage.getItem("prescriptions")) {

//    localStorage.setItem("prescriptions", JSON.stringify([]));

//}

////----------------------------------------------------

//// LOAD USER PRESCRIPTIONS

////----------------------------------------------------

//function loadUserPrescriptions() {

//    let prescriptions = JSON.parse(localStorage.getItem("prescriptions")) || [];


//    const tbody = $("#userStatusTable tbody");

//    tbody.empty();

//    if (prescriptions.length === 0) {

//        tbody.append(`<tr><td colspan="4" class="text-center text-muted">No prescriptions uploaded.</td></tr>`);

//        return;

//    }

//    prescriptions.forEach(p => {

//        tbody.append(`
//<tr>
//<td>${p.id}</td>
//<td>${p.doctor}</td>
//<td>${p.issued}</td>
//<td><span class="badge bg-${p.status === "VALIDATED" ? "success" : "warning"}">${p.status}</span></td>
//</tr>

//          `);

//    });


//    // When creating new prescription (on proceed or upload)

//    // In loadUserPrescriptions:

//    const currentId = sessionStorage.getItem('currentPrescriptionId');

//    if (currentId) {

//        const current = prescriptions.find(p => String(p.id) === String(currentId));

//        if (current && current.status === "VALIDATED") {

//            setTimeout(() => window.location.href = '../Medicine/my_order.html', 2000);

//        }

//    }


//}

////----------------------------------------------------

//// USER UPLOAD PRESCRIPTION

////----------------------------------------------------

//$("#uploadUserPrescriptionForm").on("submit", function (e) {

//    e.preventDefault();

//    let prescriptions = JSON.parse(localStorage.getItem("prescriptions")) || [];

//    const newPres = {

//        id: Date.now(),

//        customer: $("#userCustomer").val(),

//        doctor: $("#userDoctor").val(),

//        issued: new Date().toISOString().slice(0, 10),

//        status: "PENDING"

//    };

//    sessionStorage.setItem('currentPrescriptionId', String(newPres.id));

//    prescriptions.push(newPres);

//    localStorage.setItem("prescriptions", JSON.stringify(prescriptions));

//    alert("Prescription submitted to pharmacist!");

//    this.reset();

//    loadUserPrescriptions();

//});

//loadUserPrescriptions();

//function completeTimer() {

//    $('#timerCount').text('✓');

//    $('#progressBar').css('width', '100%').removeClass('bg-success bg-warning bg-danger').addClass('bg-success');

//    $('#messageContainer').html(`
//<div class="alert alert-success">
//<i class="bi bi-check-circle"></i> Prescription verified successfully!
//</div>
//<p class="mt-3 text-muted">Your order has been confirmed. Redirecting...</p>

//            `);

//    $('#cancelBtn').prop('disabled', true);

//    // Redirect after 3 seconds

//    setTimeout(function () {

//        window.location.href = '../Medicine/my_order.html';

//    }, 3000);

//}

$("#cancelBtn").click(function () {

    window.location.href = $(this).data("url");

});

