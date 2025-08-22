function loadTenantUsers(container) {
    displayLoading(container);
    $.ajax({
        url: "/Dashboard/GetUsersPartial",
        type: "GET",
        success: function(result) {
            $(container).html(result);
        },
        error: function(xhr, status, error) {
            displayError(container, "Ocorreu um erro ao carregar os usuários.");
            console.warn(error);
        }
    });
}

function loadTenantGroups(container) {
    displayLoading(container);
    $.ajax({
        url: "/Dashboard/GetGroupsPartial",
        type: "GET",
        success: function(result) {
            $(container).html(result);
        },
        error: function(xhr, status, error) {
            displayError(container, "Ocorreu um erro ao carregar os grupos.");
            console.warn(error);
        }
    });
}

function loadTenantSignInLogs(container) {
    displayLoading(container);
    $.ajax({
        url: "/Dashboard/GetSignInsPartial",
        type: "GET",
        success: function(result) {
            $(container).html(result);
        },
        error: function(xhr, status, error) {
            displayError(container, "Ocorreu um erro ao carregar as tentativas de login.");
            console.warn(error);
        }
    });
}