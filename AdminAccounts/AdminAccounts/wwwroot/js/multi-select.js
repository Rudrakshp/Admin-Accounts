/*
 * Multi-Select Dropdown with Search and Keyboard Navigation - ASP.NET Core Compatible
 * Modified to support List<int> model binding in ASP.NET Core
 */

class MultiSelectDropdown {
  constructor(options) {
    this.config = {
      dropdownButtonSelector: "[multi-select-custom-dropdown-button]",
      dropdownMenuSelector: "[multi-select-custom-dropdown-menu]",
      hiddenInputSelector: "[multi-select-custom-dropdown-hidden-input]",
      clearButtonSelector: "[multi-select-custom-dropdown-remove-selection]",
      hiddenInputsContainerSelector: "[multi-select-hidden-inputs-container]",
      ...options,
    };
    this.initializedDropdowns = new Set();
    this.init();
  }

  init() {
    const dropdownButtons = document.querySelectorAll(this.config.dropdownButtonSelector);
    dropdownButtons.forEach((button) => {
      if (!this.initializedDropdowns.has(button)) {
        this.setupDropdown(button);
        this.initializedDropdowns.add(button);
      }
    });
  }

  setupDropdown(dropdownButton) {
    const dropdownContainer = dropdownButton.closest("[multi-select-custom-dropdown]");
    const dropdownMenu = dropdownContainer.querySelector(this.config.dropdownMenuSelector);
    const hiddenInput = dropdownContainer.querySelector(this.config.hiddenInputSelector);
    const clearButton = dropdownButton.querySelector(this.config.clearButtonSelector);

    if (!dropdownMenu) {
      console.warn("⚠️ Dropdown menu not found for button:", dropdownButton);
      return;
    }

    const searchInput = dropdownMenu.querySelector("[multi-select-custom-dropdown-search]");
    const scrollContainer = dropdownMenu.querySelector("[multi-select-custom-dropdown-scroll-container]");
    const tableBody = dropdownMenu.querySelector("tbody");

    // Get or create hidden inputs container
    let hiddenInputsContainer = dropdownContainer.querySelector(this.config.hiddenInputsContainerSelector);
    if (!hiddenInputsContainer) {
      hiddenInputsContainer = document.createElement("div");
      hiddenInputsContainer.setAttribute("multi-select-hidden-inputs-container", "");
      hiddenInputsContainer.style.display = "none";
      dropdownContainer.appendChild(hiddenInputsContainer);
    }

    // Get the input name from the original hidden input
    const inputName = hiddenInput ? hiddenInput.getAttribute("name") : "partyIds";

    // Initialize state
    const state = {
      isOpen: false,
      focusedRowIndex: -1,
      visibleRows: [],
      allRows: [],
      selectedCount: 0,
      labelElement: dropdownButton.querySelector("[multi-select-custom-dropdown-label]"),
      hiddenInput: hiddenInput,
      clearButton: clearButton,
      dropdownContainer: dropdownContainer,
      dropdownMenu: dropdownMenu,
      dropdownButton: dropdownButton,
      hiddenInputsContainer: hiddenInputsContainer,
      inputName: inputName,
    };

    // Auto-assign row indices and populate allRows
    const rows = Array.from(tableBody.querySelectorAll("tr"));
    rows.forEach((row, index) => {
      row.setAttribute("data-row-index", index);
      state.allRows.push(row);
    });
    dropdownButton._dropdownState = state;

    // Setup event listeners
    this.setupEventListeners(dropdownButton, dropdownMenu, searchInput, scrollContainer, tableBody, state);

    // Setup clear button functionality
    this.setupClearButton(state);

    // Handle pre-selected values from hidden input or hidden inputs container
    this.handlePreSelectedValues(state);

    // Initialize selected values from existing checked checkboxes
    this.updateLabelOnly(state);

    // Update clear button visibility based on initial state
    this.updateClearButtonVisibility(state);

    // Hide the original hidden input if it exists (we'll use multiple inputs instead)
    if (hiddenInput) {
      hiddenInput.style.display = "none";
      hiddenInput.disabled = true;
    }
  }

  setupClearButton(state) {
    if (!state.clearButton) return;

    state.clearButton.addEventListener("click", (event) => {
      event.preventDefault();
      event.stopPropagation();
      this.clearAllSelections(state.dropdownButton);
    });
  }

  updateClearButtonVisibility(state) {
    if (!state.clearButton) return;

    const hasSelections = state.selectedCount > 0;

    if (hasSelections) {
      state.clearButton.classList.remove("d-none");
    } else {
      state.clearButton.classList.add("d-none");
    }
  }

  handlePreSelectedValues(state) {
    let preSelectedValues = [];

    // PRIORITY 1: Check for onpageload-selection span (ViewBag values)
    const onPageLoadSpan = state.dropdownContainer.querySelector("[multi-select-custom-dropdown-onpageload-selection]");
    if (onPageLoadSpan && onPageLoadSpan.textContent.trim()) {
      preSelectedValues = onPageLoadSpan.textContent
        .trim()
        .split(",")
        .map((val) => val.trim())
        .filter((val) => val);
      console.log("📋 Pre-selected values from onpageload span:", preSelectedValues);
    }

    // PRIORITY 2: Try to get values from the hidden inputs container
    if (preSelectedValues.length === 0) {
      const existingInputs = state.hiddenInputsContainer.querySelectorAll("input[type='hidden']");
      if (existingInputs.length > 0) {
        preSelectedValues = Array.from(existingInputs)
          .map((input) => input.value.trim())
          .filter((val) => val);
      }
    }

    // PRIORITY 3: Fallback to original hidden input if it has comma-separated values
    if (preSelectedValues.length === 0 && state.hiddenInput && state.hiddenInput.value) {
      preSelectedValues = state.hiddenInput.value
        .split(",")
        .map((val) => val.trim())
        .filter((val) => val);
    }

    if (preSelectedValues.length === 0) {
      return;
    }

    console.log("✅ Processing pre-selected values:", preSelectedValues);

    // Check checkboxes that match the pre-selected values
    let matchedCount = 0;
    state.allRows.forEach((row) => {
      if (row.getAttribute("data-clear-all") === "true") return;

      const checkbox = row.querySelector("input[type='checkbox']");
      if (checkbox && preSelectedValues.includes(checkbox.value)) {
        checkbox.checked = true;
        matchedCount++;
        console.log(`✅ Auto-selected checkbox with value: ${checkbox.value}`);
      }
    });

    console.log(`📊 Auto-selection complete: ${matchedCount} checkboxes selected`);

    // Update both the label AND create the hidden inputs for form submission
    this.updateSelectedValues(state);
  }

  setupEventListeners(button, menu, searchInput, scrollContainer, tableBody, state) {
    // Toggle dropdown on click
    button.addEventListener("click", (event) => {
      if (event.target.matches(this.config.clearButtonSelector)) {
        return;
      }
      event.preventDefault();
      this.MultiSelecttoggleDropdown(button, menu, searchInput, state);
    });

    // Open dropdown on Enter or Space
    button.addEventListener("keydown", (event) => {
      if (event.key === "Enter" || event.key === " ") {
        event.preventDefault();
        if (menu.classList.contains("d-none")) {
          this.openDropdown(menu, searchInput, state);
        }
      }
    });

    // Search functionality
    searchInput.addEventListener("input", (event) => {
      const query = event.target.value.toLowerCase().trim();
      this.filterRows(tableBody, query, state);
      state.focusedRowIndex = -1;
      this.clearRowFocus(state.allRows);
    });

    // Keyboard navigation on search input
    searchInput.addEventListener("keydown", (event) => {
      if (event.key === "ArrowDown") {
        event.preventDefault();
        this.navigateToRow(1, state, scrollContainer);
      } else if (event.key === "ArrowUp") {
        event.preventDefault();
        this.navigateToRow(-1, state, scrollContainer);
      } else if (event.key === "ArrowLeft" || event.key === "ArrowRight" || event.code === "Space") {
        event.preventDefault();
        this.toggleFocusedRowAndAdvance(state, scrollContainer);
      } else if (event.key === "Escape") {
        this.closeDropdown(menu);
        button.focus();
      }
    });

    // Close when clicking outside
    document.addEventListener("click", (event) => {
      const isInButton = button.contains(event.target);
      const isInMenu = menu.contains(event.target);

      if (!isInButton && !isInMenu && !menu.classList.contains("d-none")) {
        this.closeDropdown(menu);
      }
    });

    // Close when focus moves away
    document.addEventListener("focusin", (event) => {
      const isInButton = button.contains(event.target);
      const isInMenu = menu.contains(event.target);

      if (!isInButton && !isInMenu && !menu.classList.contains("d-none")) {
        this.closeDropdown(menu);
      }
    });

    // Handle row clicks
    state.allRows.forEach((row, index) => {
      // Handle clear row specially
      if (row.getAttribute("data-clear-all") === "true") {
        row.addEventListener("click", (event) => {
          event.preventDefault();
          event.stopPropagation();
          this.clearAllSelections(state.dropdownButton);
        });
        return;
      }

      // Regular row handling
      const checkbox = row.querySelector("input[type='checkbox']");
      if (checkbox) {
        checkbox.addEventListener("change", (event) => {
          this.updateSelectedValues(state);
        });

        row.addEventListener("click", (event) => {
          event.stopPropagation();

          if (event.target !== checkbox && event.target.type !== "checkbox") {
            event.preventDefault();
            checkbox.checked = !checkbox.checked;
            checkbox.dispatchEvent(new Event("change", { bubbles: true }));
          }
        });
      }
    });
  }

  filterRows(tableBody, query, state) {
    const rows = state.allRows;
    state.visibleRows = [];

    rows.forEach((row) => {
      if (row.getAttribute("data-clear-all") === "true") {
        row.style.display = "";
        state.visibleRows.push(row);
        return;
      }

      const text = row.textContent.toLowerCase();
      const isVisible = query === "" || text.includes(query);

      if (isVisible) {
        row.style.display = "";
        state.visibleRows.push(row);
      } else {
        row.style.display = "none";
      }
    });
  }

  navigateToRow(direction, state, scrollContainer) {
    if (state.visibleRows.length === 0) return;

    this.clearRowFocus(state.allRows);

    let newIndex = state.focusedRowIndex + direction;

    if (newIndex >= state.visibleRows.length) {
      newIndex = 0;
    } else if (newIndex < 0) {
      newIndex = state.visibleRows.length - 1;
    }

    state.focusedRowIndex = newIndex;
    const focusedRow = state.visibleRows[newIndex];

    focusedRow.classList.add("bg-light");
    this.scrollToRow(focusedRow, scrollContainer);
  }

  scrollToRow(row, scrollContainer) {
    const containerRect = scrollContainer.getBoundingClientRect();
    const rowRect = row.getBoundingClientRect();

    const containerTop = scrollContainer.scrollTop;
    const containerBottom = containerTop + scrollContainer.clientHeight;

    const rowTop = row.offsetTop;
    const rowBottom = rowTop + row.offsetHeight;

    if (rowTop < containerTop) {
      scrollContainer.scrollTop = rowTop;
    } else if (rowBottom > containerBottom) {
      scrollContainer.scrollTop = rowBottom - scrollContainer.clientHeight;
    }
  }

  toggleFocusedRowAndAdvance(state, scrollContainer) {
    if (state.focusedRowIndex >= 0 && state.focusedRowIndex < state.visibleRows.length) {
      const focusedRow = state.visibleRows[state.focusedRowIndex];

      if (focusedRow.getAttribute("data-clear-all") === "true") {
        this.navigateToRow(1, state, scrollContainer);
        return;
      }

      const checkbox = focusedRow.querySelector("input[type='checkbox']");

      if (checkbox) {
        checkbox.checked = !checkbox.checked;
        checkbox.dispatchEvent(new Event("change", { bubbles: true }));

        if (state.focusedRowIndex < state.visibleRows.length - 1) {
          this.navigateToRow(1, state, scrollContainer);
        } else {
          this.navigateToRow(-(state.visibleRows.length - 1), state, scrollContainer);
        }
      }
    }
  }

  /**
   * NEW: Create multiple hidden inputs for ASP.NET Core model binding
   */
  updateSelectedValues(state) {
    const checkedBoxes = state.allRows.filter((row) => {
      if (row.getAttribute("data-clear-all") === "true") return false;

      const checkbox = row.querySelector("input[type='checkbox']");
      return checkbox && checkbox.checked;
    });

    state.selectedCount = checkedBoxes.length;

    // Get the checked values (IDs)
    const checkedValues = checkedBoxes.map((row) => {
      const checkbox = row.querySelector("input[type='checkbox']");
      return checkbox.value;
    });

    // Clear existing hidden inputs
    state.hiddenInputsContainer.innerHTML = "";

    // Create a hidden input for each selected value
    // This allows ASP.NET Core to bind to List<int> partyIds
    checkedValues.forEach((value) => {
      const input = document.createElement("input");
      input.type = "hidden";
      input.name = state.inputName; // e.g., "partyIds"
      input.value = value;
      state.hiddenInputsContainer.appendChild(input);
    });

    // Update the label text
    if (state.labelElement) {
      state.labelElement.textContent = `${state.selectedCount} options selected`;
    }

    // Update clear button visibility
    this.updateClearButtonVisibility(state);
  }

  updateLabelOnly(state) {
    const checkedBoxes = state.allRows.filter((row) => {
      if (row.getAttribute("data-clear-all") === "true") return false;

      const checkbox = row.querySelector("input[type='checkbox']");
      return checkbox && checkbox.checked;
    });

    state.selectedCount = checkedBoxes.length;

    if (state.labelElement) {
      state.labelElement.textContent = `${state.selectedCount} options selected`;
    }

    this.updateClearButtonVisibility(state);
  }

  selectFocusedRow(state) {
    if (state.focusedRowIndex >= 0 && state.focusedRowIndex < state.visibleRows.length) {
      const focusedRow = state.visibleRows[state.focusedRowIndex];

      if (focusedRow.getAttribute("data-clear-all") === "true") {
        this.clearAllSelections(state.dropdownButton);
        return;
      }

      const checkbox = focusedRow.querySelector("input[type='checkbox']");
      if (checkbox) {
        checkbox.checked = !checkbox.checked;
        checkbox.dispatchEvent(new Event("change", { bubbles: true }));
      }
    }
  }

  clearRowFocus(allRows) {
    allRows.forEach((row) => {
      row.classList.remove("bg-light");
    });
  }

  MultiSelecttoggleDropdown(button, menu, searchInput, state) {
    if (menu.classList.contains("d-none")) {
      this.openDropdown(menu, searchInput, state);
    } else {
      this.closeDropdown(menu);
    }
  }

  openDropdown(menu, searchInput, state) {
    menu.classList.remove("d-none");
    state.isOpen = true;

    searchInput.value = "";
    this.filterRows(menu.querySelector("tbody"), "", state);
    state.focusedRowIndex = -1;
    this.clearRowFocus(state.allRows);

    this.updateLabelOnly(state);

    setTimeout(() => {
      searchInput.focus();
    }, 50);
  }

  closeDropdown(menu) {
    menu.classList.add("d-none");
  }

  clearAllSelections(dropdownButton) {
    const state = dropdownButton._dropdownState;
    if (!state) return;

    // Uncheck all checkboxes
    state.allRows.forEach((row) => {
      if (row.getAttribute("data-clear-all") === "true") return;

      const checkbox = row.querySelector("input[type='checkbox']");
      if (checkbox && checkbox.checked) {
        checkbox.checked = false;
        checkbox.dispatchEvent(new Event("change", { bubbles: true }));
      }
    });

    // Clear all hidden inputs
    state.hiddenInputsContainer.innerHTML = "";

    // Update label
    if (state.labelElement) {
      state.labelElement.textContent = "0 options selected";
    }

    // Update clear button visibility
    state.selectedCount = 0;
    this.updateClearButtonVisibility(state);
  }

  static clearAllSelectionsForDropdown(dropdownContainer) {
    const button = dropdownContainer.querySelector("[multi-select-custom-dropdown-button]");
    if (button && button._dropdownState) {
      const instance = new MultiSelectDropdown();
      instance.clearAllSelections(button);
    }
  }

  static setPreSelectedValues(dropdownContainer, values) {
    const button = dropdownContainer.querySelector("[multi-select-custom-dropdown-button]");
    const hiddenInputsContainer = dropdownContainer.querySelector("[multi-select-hidden-inputs-container]");

    if (button && button._dropdownState && hiddenInputsContainer) {
      const instance = new MultiSelectDropdown();
      const state = button._dropdownState;

      // Clear existing hidden inputs
      hiddenInputsContainer.innerHTML = "";

      // Create hidden inputs for each value
      values.forEach((value) => {
        const input = document.createElement("input");
        input.type = "hidden";
        input.name = state.inputName;
        input.value = value;
        hiddenInputsContainer.appendChild(input);
      });

      // Process the pre-selected values
      instance.handlePreSelectedValues(state);
    }
  }
}

// Initialize on DOMContentLoaded
document.addEventListener("DOMContentLoaded", () => {
  new MultiSelectDropdown();
});
