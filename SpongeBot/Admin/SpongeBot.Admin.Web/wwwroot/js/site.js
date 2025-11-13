// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

(function ()
{
    'use strict'
    const forms = document.querySelectorAll('.needs-validation');

    Array.from(forms).forEach(form =>
    {
        form.addEventListener('submit',  function (event)
        {
            if (!form.checkValidity())
            {
                event.preventDefault();
                event.stopPropagation();
            }
            form.classList.add('was-validated');
        }, false);
    })

    const inputs = document.querySelectorAll('input, textarea');

    inputs.forEach(input =>
    {
        input.addEventListener('blur', function ()
        {
            this.checkValidity();

            if (this.validity.valid)
            {
                this.classList.remove("is-invalid");
                this.classList.add("is-valid");
            }
            else
            {
                this.classList.remove("is-valid");
                this.classList.add("is-invalid");
            }
        });

        input.addEventListener('input', function()
        {
            if (this.validity.valid)
            {
                this.classList.remove("is-invalid");
                this.classList.add("is-valid");
            }
            else
            {
                this.classList.remove("is-valid");
                this.classList.add("is-invalid");
            }
        });
    });
})();
