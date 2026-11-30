$.validator.addMethod("futuredate", function (value, element) {
    if (!value) {
        return true;
    }

    return new Date(value) >= new Date();
});

$.validator.unobtrusive.adapters.addBool("futuredate");