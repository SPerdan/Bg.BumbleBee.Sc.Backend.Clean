/**
 * File upload Content Type
 */
$.validator.unobtrusive.adapters.addSingleVal("contenttype", "allowedcontenttypes");

$.validator.addMethod("contenttype", function (value, element, allowedcontenttypes) {
    if (!this.optional(element)) {
        let allFilesAreAllowed = true;

        for (let file of element.files) {
            const sFileName = file.name;
            const regex = new RegExp("(.*?)\.(" + allowedcontenttypes + ")$");

            if (!regex.test(sFileName)) {
                allFilesAreAllowed = false;
                break;
            }
        }

        return allFilesAreAllowed;
    }
    return true;
});