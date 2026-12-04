<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GridColumnFilter.ascx.cs" Inherits="InventoryManagement.GridColumnFilter" %>

<script type="text/javascript">
    function initGridColumnFilter(gridClientId, skipColIndices) {
        var grid = document.getElementById(gridClientId);
        if (!grid) return;

        var thead = grid.querySelector("thead");
        var headerRow = thead ? thead.rows[0] : grid.rows[0];
        if (!headerRow) return;

        // Avoid initializing twice on partial postbacks
        if (headerRow.getAttribute("data-filter-init") === "true") return;
        headerRow.setAttribute("data-filter-init", "true");

        var filterInputs = [];

        for (var c = 0; c < headerRow.cells.length; c++) {
            if (skipColIndices.indexOf(c) !== -1) continue;

            var th = headerRow.cells[c];
            var input = document.createElement("input");
            input.type = "text";
            input.placeholder = "Filter...";
            input.className = "form-control form-control-sm mt-1";
            input.setAttribute("data-col-index", c);

            // Prevent header click events (like sorting) when clicking the input
            input.addEventListener("click", function (e) { e.stopPropagation(); });
            input.addEventListener("keyup", applyFilters);
            input.addEventListener("change", applyFilters);

            th.appendChild(input);
            filterInputs.push(input);
        }

        function getCellText(cell) {
            if (!cell) return "";
            // 1. Check if cell has a DropDownList (<select>)
            var select = cell.querySelector("select");
            if (select && select.selectedIndex >= 0) {
                return select.options[select.selectedIndex].text.trim().toLowerCase();
            }
            // 2. Check if cell has a TextBox (<input>)
            var inp = cell.querySelector("input[type='text'], input[type='number']");
            if (inp) {
                return (inp.value || "").trim().toLowerCase();
            }
            // 3. Fallback to plain text
            return (cell.innerText || cell.textContent || "").trim().toLowerCase();
        }

        function applyFilters() {
            var rows = grid.querySelectorAll("tbody tr");
            var totalQty = 0;
            var totalOnline = 0;

            rows.forEach(function (row) {
                // Skip header or footer rows if tbody contains them
                if (row.querySelector("th") || row.classList.contains("removeGridFooterBorder")) return;

                var isMatch = true;
                for (var i = 0; i < filterInputs.length; i++) {
                    var filterVal = filterInputs[i].value.trim().toLowerCase();
                    if (!filterVal) continue;

                    var colIdx = parseInt(filterInputs[i].getAttribute("data-col-index"), 10);
                    var cellText = getCellText(row.cells[colIdx]);

                    if (cellText.indexOf(filterVal) === -1) {
                        isMatch = false;
                        break;
                    }
                }

                row.style.display = isMatch ? "" : "none";

                // Optional: Recalculate visible footer totals (Quantity = col 2, Online = col 3)
                if (isMatch) {
                    var qtyInp = row.cells[2] ? row.cells[2].querySelector("input") : null;
                    var onlInp = row.cells[3] ? row.cells[3].querySelector("input") : null;
                    if (qtyInp && qtyInp.value) totalQty += parseFloat(qtyInp.value) || 0;
                    if (onlInp && onlInp.value) totalOnline += parseFloat(onlInp.value) || 0;
                }
            });

            // Update footer labels if present
            var lblQty = grid.querySelector("[id*='LblFooterTotalQuantity']");
            var lblOnline = grid.querySelector("[id*='LblFooterTotalOnlineQty']");
            if (lblQty) lblQty.innerText = totalQty;
            if (lblOnline) lblOnline.innerText = totalOnline;
        }
    }
</script>
