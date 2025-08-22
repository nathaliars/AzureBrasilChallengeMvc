function displayError(containerId, message) {
    const errorHtml = `<div class="alert alert-danger" role="alert">${message}</div>`;
    $(containerId).html(errorHtml);
}

function displayLoading(containerId, message) {
    const loadingHtml = `<div class="d-flex justify-content-center">
        <div class="spinner-border" role="status">
            <span class="visually-hidden">${message ?? 'Loading...'}</span>
        </div>
    </div>`;
    $(containerId).html(loadingHtml);
}
