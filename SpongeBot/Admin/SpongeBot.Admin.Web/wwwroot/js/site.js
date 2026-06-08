// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

const learnersTextArea = document.getElementById('learnersTextArea');
if (learnersTextArea) {
    learnersTextArea.addEventListener('input', validateLearners);
}

function validateLearners() {
    const textArea = document.getElementById('learnersTextArea');
    const errorElement = document.getElementById('learnersError');

    if (!textArea || !errorElement) return;

    const text = textArea.value;

    if (!text.trim()) {
        errorElement.style.display = 'none';
        return;
    }

    const lines = text.split(/\r?\n/);

    for (let i = 0; i < lines.length; i++) {
        const line = lines[i].trim();
        if (line === '') continue;

        const words = line.split(' ').filter(word => word !== '');

        if (words.length !== 2 && words.length !== 3) {
            errorElement.textContent = 'Укажите "Фамилия Имя" или "Фамилия Имя Отчество"';
            errorElement.style.display = 'block';
            return;
        }
    }

    errorElement.style.display = 'none';
}

const confirmationModal = document.getElementById('confirmationModal');
if (confirmationModal) {
    confirmationModal.addEventListener('show.bs.modal', e => {
        const btn = e.relatedTarget;
        const form = document.querySelector('#confirmationForm');
        if (form && btn) {
            form.action = btn.dataset.action || form.action;
            const modalItemId = document.getElementById('modalItemId');
            const modalBody = document.getElementById('modalBody');
            const confirmBtn = document.querySelector('#confirmationModal .btn-primary');

            if (modalItemId) modalItemId.value = btn.dataset.id;
            if (modalBody) modalBody.innerHTML = btn.dataset.body;
            if (confirmBtn) confirmBtn.textContent = btn.dataset.btnText;
        }
    });
}

// Отправка одной и той же формы на разные эндпоинты
function actionSelectionForm(actionUrl) {
    const form = document.getElementById('requestForm');
    if (!form) return;

    if (!form.checkValidity()) {
        form.classList.add('was-validated');
        return;
    }

    const formData = new FormData(form);

    fetch(actionUrl, {
        method: 'POST',
        body: formData,
    })
        .then(async response => {
            if (!response.ok) {
                try {
                    const contentType = response.headers.get('content-type');
                    if (contentType && contentType.includes('application/json')) {
                        const json = await response.json();
                        if (Array.isArray(json)) {
                            const errorMessages = json.map(e => `${e.field}: ${e.message}`).join('\n');
                            alert('Ошибка валидации:\n' + errorMessages);
                        } else {
                            alert('Не удалось выполнить действие. Код ошибки: ' + response.status);
                        }
                    } else {
                        alert('Не удалось выполнить действие. Код ошибки: ' + response.status);
                    }
                } catch {
                    alert('Не удалось выполнить действие. Код ошибки: ' + response.status);
                }
                return;
            }

            if (response.redirected) {
                window.location.href = response.url;
                return;
            }

            const contentType = response.headers.get('content-type');
            if (contentType && contentType.includes('text/html')) {
                const html = await response.text();
                const parser = new DOMParser();
                const doc = parser.parseFromString(html, 'text/html');
                const scrollY = window.scrollY;
                document.body.innerHTML = doc.body.innerHTML;
                window.scrollTo(0, scrollY);
            } else {
                window.location.reload();
            }
        })
        .catch((error) => {
            console.error('actionSelectionForm error:', error);
            alert('Не удалось выполнить действие. Проверьте подключение к сети.');
        });
}
