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
