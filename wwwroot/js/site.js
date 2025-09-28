let subjectCount = 0;

// Add Subject Function
function addSubject() {
    subjectCount++;
    const container = document.getElementById('subjectsContainer');
    const subjectHtml = `
                <div class="subject-card" id="subject-${subjectCount}">
                    <div class="subject-header">
                        <h6 class="subject-number mb-0">مادة ${subjectCount}</h6>
                        <button type="button" class="btn btn-danger-enhanced btn-sm" onclick="removeSubject(${subjectCount})">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                    
                    <div class="row g-3">
                        <div class="col-md-8">
                            <div class="form-floating">
                                <input type="text" class="form-control" id="subjectName-${subjectCount}" placeholder="اسم المادة" required>
                                <label for="subjectName-${subjectCount}">اسم المادة</label>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="form-floating">
                                <select class="form-select" id="subjectHours-${subjectCount}" onchange="updateTotalHours()">
                                    <option value="1">ساعة واحدة</option>
                                    <option value="2">ساعتان</option>
                                    <option value="3" selected>3 ساعات</option>
                                    <option value="4">4 ساعات</option>
                                </select>
                                <label for="subjectHours-${subjectCount}">عدد الساعات</label>
                            </div>
                        </div>
                    </div>
                </div>
            `;

    container.insertAdjacentHTML('beforeend', subjectHtml);
    updateTotalHours();

    // Show total hours display
    document.getElementById('totalHoursDisplay').style.display = 'block';
}

// Remove Subject Function
function removeSubject(id) {
    const subject = document.getElementById(`subject-${id}`);
    if (subject) {
        subject.remove();
        updateTotalHours();
    }
}

// Update Total Hours
function updateTotalHours() {
    const hourSelects = document.querySelectorAll('[id^="subjectHours-"]');
    let total = 0;

    hourSelects.forEach(select => {
        total += parseInt(select.value) || 0;
    });

    const totalElement = document.getElementById('totalHours');
    const progressElement = document.getElementById('hoursProgress');

    if (totalElement) {
        totalElement.textContent = total;
    }

    if (progressElement) {
        const percentage = Math.min((total / 30) * 100, 100);
        progressElement.style.width = percentage + '%';

        // Change color based on load
        if (percentage > 80) {
            progressElement.className = 'progress-bar bg-danger';
        } else if (percentage > 60) {
            progressElement.className = 'progress-bar bg-warning';
        } else {
            progressElement.className = 'progress-bar bg-success';
        }
    }
}

// Form Submit Handler
document.addEventListener('DOMContentLoaded', function () {
    const gpaForm = document.getElementById('gpaForm');

    gpaForm.addEventListener('submit', function (e) {
        e.preventDefault();
        calculateGPA();
    });

    // Add initial subject
    addSubject();
});