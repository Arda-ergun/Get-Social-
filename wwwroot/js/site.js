// ==========================================
// GET SOCIAL — JavaScript (Week 7-10 konuları)
// ==========================================

// --- getEvenNumbers (Week 7) ---
function getEvenNumbers(arr) {
  return arr.filter(n => n % 2 === 0);
}

// --- reverseString (Week 7) ---
function reverseString(str) {
  let result = '';
  for (let i = str.length - 1; i >= 0; i--) {
    result += str[i];
  }
  return result;
}

// --- Karakter sayacı (Week 10) ---
function initCharCounter(inputId, counterId, maxLen) {
  const input = document.getElementById(inputId);
  const counter = document.getElementById(counterId);
  if (!input || !counter) return;
  input.addEventListener('input', () => {
    const len = input.value.length;
    counter.textContent = len;
    counter.style.color = len > maxLen * 0.8 ? '#e74c3c' : 'var(--text-muted)';
  });
}

// --- DOM: p renklerini değiştir (Week 10) ---
function changeParaColors() {
  document.querySelectorAll('.post-body').forEach((p, i) => {
    const colors = ['#1a8cd8', '#27ae60', '#f39c12', '#9b59b6'];
    p.style.color = colors[i % 4];
  });
}

// --- DOM: h2 uppercase (Week 10) ---
function uppercaseHeadings() {
  document.querySelectorAll('h2, h5.post-name').forEach(h => {
    h.textContent = h.textContent.toUpperCase();
  });
}

// --- Toggle like button (Week 10) ---
function toggleLikeUI(btn) {
  const icon = btn.querySelector('i');
  if (btn.classList.contains('liked')) {
    btn.classList.remove('liked');
    btn.style.color = '';
    icon.className = 'bi bi-heart';
  } else {
    btn.classList.add('liked');
    btn.style.color = '#e74c3c';
    icon.className = 'bi bi-heart-fill';
  }
}

// --- Live text preview (Week 10) ---
function initLivePreview(inputId, previewId) {
  const input = document.getElementById(inputId);
  const preview = document.getElementById(previewId);
  if (!input || !preview) return;
  input.addEventListener('input', () => {
    preview.textContent = input.value || 'Preview appears here...';
  });
}

// --- List item ekle/sil (Week 10) ---
function addListItem(inputId, listId) {
  const input = document.getElementById(inputId);
  const list = document.getElementById(listId);
  if (!input || !list || !input.value.trim()) return;
  const li = document.createElement('li');
  li.className = 'list-group-item d-flex justify-content-between align-items-center';
  li.style.cssText = 'background:var(--dark2);color:var(--text);border-color:var(--border)';
  li.innerHTML = `${input.value} <span class="badge bg-danger" style="cursor:pointer" onclick="this.parentElement.remove()"><i class="bi bi-x"></i></span>`;
  list.appendChild(li);
  input.value = '';
}

// --- Password strength (Week 8) ---
function checkPasswordStrength(val) {
  const bar = document.getElementById('strengthBar');
  const text = document.getElementById('strengthText');
  if (!bar) return;
  let score = 0;
  if (val.length >= 6) score++;
  if (val.length >= 10) score++;
  if (/[A-Z]/.test(val)) score++;
  if (/[0-9]/.test(val)) score++;
  if (/[^A-Za-z0-9]/.test(val)) score++;
  const levels = [
    { w: '20%', cls: 'bg-danger', t: 'Very Weak' },
    { w: '40%', cls: 'bg-warning', t: 'Weak' },
    { w: '60%', cls: 'bg-info', t: 'Fair' },
    { w: '80%', cls: 'bg-primary', t: 'Strong' },
    { w: '100%', cls: 'bg-success', t: 'Very Strong' }
  ];
  const l = levels[Math.min(score - 1, 4)] || levels[0];
  bar.style.width = l.w;
  bar.className = 'progress-bar ' + l.cls;
  if (text) text.textContent = l.t;
}

// --- Toggle password visibility ---
function togglePass(inputId, btn) {
  const input = document.getElementById(inputId);
  const icon = btn.querySelector('i');
  if (input.type === 'password') {
    input.type = 'text';
    icon.className = 'bi bi-eye-slash';
  } else {
    input.type = 'password';
    icon.className = 'bi bi-eye';
  }
}

// --- Table filter (Week 7 Dashboard) ---
function filterTable(q) {
  document.querySelectorAll('tbody tr').forEach(row => {
    row.style.display = row.textContent.toLowerCase().includes(q.toLowerCase()) ? '' : 'none';
  });
}

// --- JS Type Coercion demo (Week 8) ---
function runCoercionDemo() {
  let x = "10"; let y = 5;
  alert(`JavaScript Type Coercion:\n\n"10" + 5 = "${x + y}" (string concat)\n"10" - 5 = ${x - y} (numeric)\nNumber("10") + 5 = ${Number(x) + y} (numeric)`);
}

// --- Init on load ---
document.addEventListener('DOMContentLoaded', () => {
  initCharCounter('postContent', 'charCount', 280);
  initLivePreview('postContent', 'livePreview');
});
