// DateRangePicker init - placed in site.js per requirement appendix
$(function () {
    $('#datePicker').daterangepicker({
        singleDatePicker: true,
        showDropdowns: true,
        autoApply: true,
        locale: { format: 'MM/DD/YYYY' }
    });
});
