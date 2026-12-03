let currentPage = 1;
let latestPageRequestId = 0;

const tableContainer = document.getElementById('tableContainer');

if (tableContainer) {
    const loadFormUrl = tableContainer.dataset.loadFormUrl;
    const getTodosUrl = tableContainer.dataset.getTodosUrl;

    const modalElement = document.getElementById('modal');
    const modalContent = document.getElementById('modalContent');

    const modalForm = new bootstrap.Modal(modalElement, { keyboard: true });
    const modalDeleteForm = new bootstrap.Modal(
        document.getElementById('modalDelete'),
        { keyboard: true }
    );

    async function openAdd() {
        await openTodoForm(loadFormUrl);
    }

    async function openEdit(id) {
        await openTodoForm(`${loadFormUrl}/${encodeURIComponent(id)}`);
    }

    async function openTodoForm(url) {
        try {
            const response = await fetch(url);

            if (!response.ok) {
                throw new Error(`Could not load the form (HTTP ${response.status}).`);
            }

            modalContent.innerHTML = await response.text();
            modalForm.show();

            modalContent.querySelector('input:not([type="hidden"]), textarea')?.focus();
        } catch (error) {
            console.error('Error loading the modal:', error);
        }
    }

    function openDelete(id) {
        document.getElementById('deleteTodoId').value = id;
        modalDeleteForm.show();
    }

    async function submitDelete(event) {
        event.preventDefault();

        const deleteForm = event.target;
        const submitButton = deleteForm.querySelector('button[type="submit"]');
        submitButton.disabled = true;

        try {
            const response = await fetch(deleteForm.action, {
                method: 'POST',
                body: new FormData(deleteForm)
            });
            const result = await response.json();

            if (!response.ok || !result.success) {
                throw new Error(result.message || `The delete request failed (HTTP ${response.status}).`);
            }

            modalDeleteForm.hide();
            await loadPage(currentPage);
        } catch (error) {
            console.error('Error deleting the to-do:', error);
        } finally {
            submitButton.disabled = false;
        }
    }

    async function submitTodo(event) {
        event.preventDefault();

        const todoForm = event.target;
        const submitButton = todoForm.querySelector('button[type="submit"]');
        submitButton.disabled = true;

        try {
            const response = await fetch(todoForm.action, {
                method: 'POST',
                body: new FormData(todoForm)
            });

            const contentType = response.headers.get('content-type') || '';

            if (contentType.includes('application/json')) {
                const result = await response.json();

                if (!response.ok || !result.success) {
                    throw new Error('The to-do could not be saved.');
                }

                modalForm.hide();
                await loadPage(currentPage);
            } else {
                if (!response.ok) {
                    throw new Error(`The to-do could not be saved (HTTP ${response.status}).`);
                }

                modalContent.innerHTML = await response.text();
                modalContent.querySelector('input:not([type="hidden"]), textarea')?.focus();
            }
        } catch (error) {
            console.error('Error saving the to-do:', error);
        } finally {
            submitButton.disabled = false;
        }
    }

    function getPageFromUrl() {
        const page = Number(new URLSearchParams(window.location.search).get('page'));
        return Number.isInteger(page) && page > 0 ? page : 1;
    }

    function updatePageUrl(pageNumber, historyMode) {
        const url = new URL(window.location.href);

        if (pageNumber === 1) {
            url.searchParams.delete('page');
        } else {
            url.searchParams.set('page', pageNumber);
        }

        if (url.href === window.location.href) {
            return;
        }

        if (historyMode === 'push') {
            window.history.pushState(null, '', url);
        } else {
            window.history.replaceState(null, '', url);
        }
    }

    async function loadPage(pageNumber = 1, historyMode = 'replace') {
        const requestedPage = Number(pageNumber);

        if (!Number.isInteger(requestedPage) || requestedPage < 1) {
            return;
        }

        const requestId = ++latestPageRequestId;

        try {
            const requestUrl = new URL(getTodosUrl, window.location.origin);
            requestUrl.searchParams.set('currentPage', requestedPage);

            const response = await fetch(requestUrl);

            if (!response.ok) {
                throw new Error(`Could not load page ${requestedPage} (HTTP ${response.status}).`);
            }

            const html = await response.text();

            if (requestId !== latestPageRequestId) {
                return;
            }

            const responseDocument = new DOMParser().parseFromString(html, 'text/html');
            const actualPage = Number(responseDocument.querySelector('[data-current-page]')?.getAttribute('data-current-page'));

            if (!Number.isInteger(actualPage) || actualPage < 1) {
                throw new Error('The to-do list response did not include a valid current page.');
            }

            tableContainer.innerHTML = html;
            currentPage = actualPage;
            updatePageUrl(actualPage, historyMode);
        } catch (error) {
            if (requestId === latestPageRequestId) {
                updatePageUrl(currentPage, 'replace');
                console.error('Error loading the to-do list:', error);
            }
        }
    }

    document.getElementById('addButton').addEventListener('click', openAdd);

    document.addEventListener('click', (event) => {
        const editButton = event.target.closest('[data-edit-todo-id]');
        if (editButton) {
            openEdit(editButton.dataset.editTodoId);
            return;
        }

        const deleteButton = event.target.closest('[data-delete-todo-id]');
        if (deleteButton) {
            openDelete(deleteButton.dataset.deleteTodoId);
            return;
        }

        const pageLink = event.target.closest('[data-page]');
        if (pageLink) {
            event.preventDefault();
            const page = Number(pageLink.dataset.page);
            if (page !== currentPage) {
                loadPage(page, 'push');
            }
        }
    });

    document.addEventListener('submit', (event) => {
        if (event.target.matches('#todoForm')) {
            submitTodo(event);
        } else if (event.target.matches('#deleteForm')) {
            submitDelete(event);
        }
    });

    window.addEventListener('popstate', () => loadPage(getPageFromUrl()));

    loadPage(getPageFromUrl());
}
