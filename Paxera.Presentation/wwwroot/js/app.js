// Plan Usage Tracker JavaScript Application

const API_BASE_URL = '/api';

// Initialize the application
document.addEventListener('DOMContentLoaded', function() {
    loadCustomers();
    setupEventListeners();
});

function setupEventListeners() {
    // Usage form submission
    document.getElementById('usageForm').addEventListener('submit', async function(e) {
        e.preventDefault();
        await reportUsage();
    });

    // Status form submission
    document.getElementById('statusForm').addEventListener('submit', async function(e) {
        e.preventDefault();
        await checkPlanStatus();
    });
}

// Load customers and populate dropdowns
async function loadCustomers() {
    try {
        showLoading('customersTable');
        
        const response = await fetch(`${API_BASE_URL}/customers`);
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        
        const customers = await response.json();
        displayCustomersTable(customers);
        populateCustomerDropdowns(customers);
        
    } catch (error) {
        console.error('Error loading customers:', error);
        showError('customersTable', 'Failed to load customers: ' + error.message);
    }
}

// Display customers in a table
function displayCustomersTable(customers) {
    const container = document.getElementById('customersTable');
    
    if (!customers || customers.length === 0) {
        container.innerHTML = '<p class="text-muted">No customers found.</p>';
        return;
    }

    let tableHtml = `
        <div class="table-responsive">
            <table class="table table-striped table-hover">
                <thead class="table-dark">
                    <tr>
                        <th>Name</th>
                        <th>Email</th>
                        <th>Plan Status</th>
                        <th>Total/Used</th>
                        <th>Grace</th>
                        <th>Expiry Date</th>
                        <th>Status</th>
                    </tr>
                </thead>
                <tbody>
    `;

    customers.forEach(customer => {
        const plan = customer.plan;
        const statusBadge = getStatusBadge(plan);
        const expiryDate = plan ? new Date(plan.expirationDate).toLocaleDateString() : 'N/A';
        
        tableHtml += `
            <tr>
                <td><strong>${customer.name}</strong></td>
                <td>${customer.email}</td>
                <td>${statusBadge}</td>
                <td>${plan ? `${plan.totalCount}/${plan.usedCount}` : 'No Plan'}</td>
                <td>${plan ? `${plan.graceCount - plan.usedGraceCount}/${plan.graceCount}` : 'N/A'}</td>
                <td>${expiryDate}</td>
                <td>
                    <button class="btn btn-sm btn-outline-info" onclick="checkSpecificPlanStatus('${customer.id}')">
                        Check Status
                    </button>
                </td>
            </tr>
        `;
    });

    tableHtml += `
                </tbody>
            </table>
        </div>
    `;

    container.innerHTML = tableHtml;
}

// Get status badge HTML
function getStatusBadge(plan) {
    if (!plan) return '<span class="badge bg-secondary">No Plan</span>';
    
    if (plan.isOverused) {
        return '<span class="badge bg-danger">Overused</span>';
    } else if (plan.inGracePeriod) {
        return '<span class="badge bg-warning">Grace Period</span>';
    } else if (plan.isExpired) {
        return '<span class="badge bg-danger">Expired</span>';
    } else {
        return '<span class="badge bg-success">Active</span>';
    }
}

// Populate customer dropdowns
function populateCustomerDropdowns(customers) {
    const usageSelect = document.getElementById('customerId');
    const statusSelect = document.getElementById('statusCustomerId');
    
    // Clear existing options (except the first one)
    usageSelect.innerHTML = '<option value="">Select a customer...</option>';
    statusSelect.innerHTML = '<option value="">Select a customer...</option>';
    
    customers.forEach(customer => {
        const option1 = new Option(`${customer.name} (${customer.email})`, customer.id);
        const option2 = new Option(`${customer.name} (${customer.email})`, customer.id);
        
        usageSelect.add(option1);
        statusSelect.add(option2);
    });
}

// Report usage
async function reportUsage() {
    const customerId = document.getElementById('customerId').value;
    const usageCount = parseInt(document.getElementById('usageCount').value);
    const resultDiv = document.getElementById('usageResult');
    
    if (!customerId || !usageCount) {
        showError('usageResult', 'Please fill in all fields.');
        return;
    }

    try {
        showLoading('usageResult');
        
        const response = await fetch(`${API_BASE_URL}/usage/report`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                customerId: customerId,
                usageCount: usageCount
            })
        });

        const result = await response.json();
        
        if (response.ok && result.success) {
            showSuccess('usageResult', `
                <strong>Usage Reported Successfully!</strong><br>
                Message: ${result.message}<br>
                Remaining: ${result.remaining}<br>
                Grace Remaining: ${result.graceRemaining}<br>
                Status: ${result.isExpired ? 'Expired' : 'Active'}
                ${result.inGracePeriod ? ' (Grace Period)' : ''}
            `);
            
            // Reset form and reload customers
            document.getElementById('usageForm').reset();
            setTimeout(loadCustomers, 1000);
        } else {
            showError('usageResult', result.message || 'Failed to report usage');
        }
        
    } catch (error) {
        console.error('Error reporting usage:', error);
        showError('usageResult', 'Failed to report usage: ' + error.message);
    }
}

// Check plan status
async function checkPlanStatus() {
    const customerId = document.getElementById('statusCustomerId').value;
    
    if (!customerId) {
        showError('statusResult', 'Please select a customer.');
        return;
    }

    await checkSpecificPlanStatus(customerId, 'statusResult');
}

// Check specific plan status
async function checkSpecificPlanStatus(customerId, targetDiv = 'statusResult') {
    try {
        showLoading(targetDiv);
        
        const response = await fetch(`${API_BASE_URL}/plan/status/${customerId}`);
        
        if (response.ok) {
            const status = await response.json();
            
            const statusHtml = `
                <div class="card">
                    <div class="card-body">
                        <h6 class="card-title">Plan Status</h6>
                        <div class="row">
                            <div class="col-6">
                                <p><strong>Expired:</strong> ${status.isExpired ? 'Yes' : 'No'}</p>
                                <p><strong>In Grace Period:</strong> ${status.inGracePeriod ? 'Yes' : 'No'}</p>
                                <p><strong>Overused:</strong> ${status.isOverused ? 'Yes' : 'No'}</p>
                            </div>
                            <div class="col-6">
                                <p><strong>Remaining:</strong> ${status.remaining}</p>
                                <p><strong>Grace Remaining:</strong> ${status.graceRemaining}</p>
                            </div>
                        </div>
                    </div>
                </div>
            `;
            
            document.getElementById(targetDiv).innerHTML = statusHtml;
        } else {
            const error = await response.json();
            showError(targetDiv, error.message || 'Customer or plan not found');
        }
        
    } catch (error) {
        console.error('Error checking plan status:', error);
        showError(targetDiv, 'Failed to check plan status: ' + error.message);
    }
}

// Utility functions
function showLoading(elementId) {
    document.getElementById(elementId).innerHTML = `
        <div class="text-center">
            <div class="spinner-border spinner-border-sm" role="status">
                <span class="visually-hidden">Loading...</span>
            </div>
        </div>
    `;
}

function showError(elementId, message) {
    document.getElementById(elementId).innerHTML = `
        <div class="alert alert-danger" role="alert">
            <i class="fas fa-exclamation-triangle"></i> ${message}
        </div>
    `;
}

function showSuccess(elementId, message) {
    document.getElementById(elementId).innerHTML = `
        <div class="alert alert-success" role="alert">
            <i class="fas fa-check-circle"></i> ${message}
        </div>
    `;
}
