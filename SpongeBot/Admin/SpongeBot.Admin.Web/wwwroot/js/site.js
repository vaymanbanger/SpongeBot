// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

document.getElementById('learnersTextArea').addEventListener('input', validateLearners);

function validateLearners()
{
    const textArea = document.getElementById('learnersTextArea');
    const errorElement = document.getElementById('learnersError');
    const text = textArea.value;

    if (!text.trim())
    {
        errorElement.style.display = 'none';
        return;
    }

    const lines = text.split(/\r?\n/);

    for (let i = 0; i < lines.length; i++)
    {
        const line = lines[i].trim();
        if (line === '') continue;

        const words = line.split(' ').filter(word => word !== '');

        if (words.length !== 2 && words.length !== 3)
        {
            errorElement.textContent = 'Укажите "Фамилия Имя" или "Фамилия Имя Отчество"'
            errorElement.style.display = 'block';
            return;
        }
    }

    errorElement.style.display = 'none';
}

document.getElementById('confirmationModal').addEventListener('show.bs.modal', e => {
    const btn = e.relatedTarget;
    Object.assign(document.querySelector('#confirmationForm'), {
        action: btn.dataset.action
    });
    document.getElementById('modalItemId').value = btn.dataset.id;
    document.getElementById('modalBody').innerHTML = btn.dataset.body;
    document.querySelector('#confirmationModal .btn-primary').textContent = btn.dataset.btnText;
});

// Отправка одной и той же формы на разные эндпоинты
function actionSelectionForm(actionUrl) {
    const form = document.getElementById('requestForm');
    if (!form.checkValidity()) {
        form.classList.add('was-validated');
        return;
    }

    const formData = new FormData(form);
    const tokenInput = form.querySelector('[name="__RequestVerificationToken"]');
    if (tokenInput) {
        formData.append('__RequestVerificationToken', tokenInput.value);
    }

    fetch(actionUrl, {
        method: 'POST',
        body: formData,
    })
        .then(async response => {
        const contentType = response.headers.get('content-type');

        if (contentType && contentType.includes('text/html')) {
            const html = await response.text();

            if (response.redirected) {
                window.location.href = response.url;
                return;
            }

            const parser = new DOMParser();
            const doc = parser.parseFromString(html, 'text/html');
            const scrollY = window.scrollY;
            document.body.innerHTML = doc.body.innerHTML;
            window.scrollTo(0, scrollY);
        } else {
            window.location.reload();
        }
    })
    .catch(error => {
            console.error('Ошибка:', error);
            alert('Не удалось выполнить действие.');
    });
}

