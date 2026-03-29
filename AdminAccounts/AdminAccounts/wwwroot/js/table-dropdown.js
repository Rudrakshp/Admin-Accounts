/**
 * Simple Dropdown with Show/Hide functionality and Clear functionality
 * Enhanced with hidden input value monitoring for programmatic updates
 * Modified: Press Enter to select first visible row when no row is focused
 */

class SimpleDropdown {
  constructor(options = {}) {
    this.config = {
      dropdownButtonSelector: "[data-dropdown-button]",
      dropdownMenuSelector: "[data-dropdown-menu]",
      hiddenInputSelector: "[data-hidden-input]",
      clearButtonSelector: "[data-dropdown-clear]",
      ...options,
    };
    this.initializedDropdowns = new Set();
    this.hiddenInputObservers = new Map();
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
    const dropdownId = dropdownButton.getAttribute("data-dropdown-id");
    if (!dropdownId) {
      return;
    }

    const dropdownMenu = document.querySelector(`${this.config.dropdownMenuSelector}[data-dropdown-id="${dropdownId}"]`);
    const hiddenInput = document.querySelector(`${this.config.hiddenInputSelector}[data-dropdown-id="${dropdownId}"]`);
    const clearButton = dropdownButton.querySelector(this.config.clearButtonSelector);

    if (!dropdownMenu) {
      return;
    }

    if (!hiddenInput) {
      // Hidden input is optional
    }

    const tableBody = dropdownMenu.querySelector("tbody[data-dropdown-list]");
    const scrollContainer = dropdownMenu.querySelector(".max-h-60, [class*='max-h-']");

    if (!tableBody) {
      return;
    }

    // Initialize state
    const state = {
      isOpen: false,
      dropdownId: dropdownId,
      hiddenInput: hiddenInput,
      tableBody: tableBody,
      scrollContainer: scrollContainer,
      clearButton: clearButton,
      allRows: [],
      visibleRows: [],
      focusedRowIndex: -1,
    };

    // Populate allRows (including the newly added default "Select" row)
    const rows = Array.from(tableBody.querySelectorAll("tr"));
    if (rows.length === 0) {
      // No rows available
    }

    rows.forEach((row, index) => {
      row.setAttribute("data-dropdown-row-index", index);
      state.allRows.push(row);
    });

    dropdownButton._dropdownState = state;

    // Setup event listeners
    this.setupEventListeners(dropdownButton, dropdownMenu, state);

    // Setup row click handlers
    this.setupRowClickHandlers(state);

    // Setup clear button
    this.setupClearButton(state);

    // Setup hidden input monitoring for programmatic changes
    this.setupHiddenInputMonitoring(state);

    // Initialize display text from existing hidden input value
    this.initializeFromHiddenInput(state);

    // Update clear button visibility based on initial state
    this.updateClearButtonVisibility(state);
  }

  setupHiddenInputMonitoring(state) {
    if (!state.hiddenInput) return;

    let lastValue = state.hiddenInput.value || "";

    // Method 1: MutationObserver for attribute changes
    const observer = new MutationObserver((mutations) => {
      mutations.forEach((mutation) => {
        if (mutation.type === "attributes" && (mutation.attributeName === "value" || mutation.attributeName === "data-value")) {
          const currentValue = state.hiddenInput.value || "";
          if (currentValue !== lastValue) {
            lastValue = currentValue;
            this.handleProgrammaticValueChange(state, currentValue);
          }
        }
      });
    });

    observer.observe(state.hiddenInput, {
      attributes: true,
      attributeFilter: ["value", "data-value"],
    });

    // Method 2: Periodic checking (fallback)
    const intervalId = setInterval(() => {
      const currentValue = state.hiddenInput.value || "";
      if (currentValue !== lastValue) {
        lastValue = currentValue;
        this.handleProgrammaticValueChange(state, currentValue);
      }
    }, 200);

    // Method 3: Event listeners for standard events
    ["input", "change"].forEach((eventType) => {
      state.hiddenInput.addEventListener(eventType, (event) => {
        const currentValue = event.target.value || "";
        if (currentValue !== lastValue) {
          lastValue = currentValue;
          this.handleProgrammaticValueChange(state, currentValue);
        }
      });
    });

    this.hiddenInputObservers.set(state.dropdownId, { observer, intervalId });
  }

  handleProgrammaticValueChange(state, newValue) {
    this.updateDisplayFromValue(state, newValue);
    this.updateClearButtonVisibility(state);

    if (state.isOpen) {
      this.highlightMatchingRow(state, newValue);
    }
  }

  updateDisplayFromValue(state, value) {
    const button = document.querySelector(`[data-dropdown-button][data-dropdown-id="${state.dropdownId}"]`);
    if (!button) return;

    const textElement = button.querySelector("[data-dropdown-text]");
    if (!textElement) return;

    // If value is empty or "0", show "Select"
    if (!value || value.trim() === "" || value.trim() === "0") {
      textElement.textContent = "Select";
      return;
    }

    const matchingRow = state.allRows.find((row) => row.getAttribute("data-id") === value.trim());

    if (matchingRow) {
      this.updateDisplayText(matchingRow, state);
    } else {
      textElement.textContent = "Select";
    }
  }

  highlightMatchingRow(state, value) {
    if (!value || value.trim() === "" || value.trim() === "0") return;

    this.clearRowFocus(state.allRows);

    const matchingRowIndex = state.visibleRows.findIndex((row) => row.getAttribute("data-id") === value.trim());

    if (matchingRowIndex >= 0) {
      state.focusedRowIndex = matchingRowIndex;
      const focusedRow = state.visibleRows[matchingRowIndex];
      focusedRow.classList.add("bg-light");

      this.scrollToRow(focusedRow, state.scrollContainer);
    }
  }

  setupClearButton(state) {
    if (!state.clearButton) return;

    state.clearButton.addEventListener("click", (event) => {
      event.preventDefault();
      event.stopPropagation();

      this.clearSelection(state);
    });
  }

  clearSelection(state) {
    // Clear the selection by setting hidden input to empty string
    if (state.hiddenInput) {
      state.hiddenInput.value = "";
      state.hiddenInput.setAttribute("value", "");
    }

    // Reset display text to "Select"
    const button = document.querySelector(`[data-dropdown-button][data-dropdown-id="${state.dropdownId}"]`);
    if (button) {
      const textElement = button.querySelector("[data-dropdown-text]");
      if (textElement) {
        textElement.textContent = "Select";
      }
    }

    // Hide clear button since there's no selection
    this.updateClearButtonVisibility(state);

    // Trigger change event for auto-submit functionality
    if (state.hiddenInput) {
      const changeEvent = new Event("change", { bubbles: true });
      state.hiddenInput.dispatchEvent(changeEvent);
    }
  }

  updateClearButtonVisibility(state) {
    if (!state.clearButton) return;

    // Show clear button only if there's a valid selection
    const hasValue = state.hiddenInput && state.hiddenInput.value && state.hiddenInput.value.trim() !== "" && state.hiddenInput.value.trim() !== "0";

    if (hasValue) {
      state.clearButton.classList.remove("d-none");
    } else {
      state.clearButton.classList.add("d-none");
    }
  }

  setupEventListeners(button, menu, state) {
    // Toggle dropdown on click
    button.addEventListener("click", (event) => {
      if (event.target.matches(this.config.clearButtonSelector)) {
        return;
      }

      event.preventDefault();
      this.toggleDropdown(button, menu, state);
    });

    // Open dropdown on Enter key
    button.addEventListener("keydown", (event) => {
      if (event.key === "Enter") {
        event.preventDefault();
        this.toggleDropdown(button, menu, state);
      }
    });

    // Close when clicking outside
    document.addEventListener("click", (event) => {
      if (!button.contains(event.target) && !menu.contains(event.target) && !menu.classList.contains("d-none")) {
        this.closeDropdown(menu, state);
      }
    });

    // Close when focus moves away
    document.addEventListener("focusin", (event) => {
      if (!button.contains(event.target) && !menu.contains(event.target) && !menu.classList.contains("d-none")) {
        this.closeDropdown(menu, state);
      }
    });
  }

  toggleDropdown(button, menu, state) {
    if (menu.classList.contains("d-none")) {
      this.openDropdown(menu, state);
    } else {
      this.closeDropdown(menu, state);
    }
  }

  openDropdown(menu, state) {
    menu.classList.remove("d-none");
    state.isOpen = true;

    // Reset filter and show all rows
    this.filterRows("", state);
    state.focusedRowIndex = -1;
    this.clearRowFocus(state.allRows);

    // If there's a current value, highlight the matching row
    if (state.hiddenInput && state.hiddenInput.value && state.hiddenInput.value.trim() !== "" && state.hiddenInput.value.trim() !== "0") {
      this.highlightMatchingRow(state, state.hiddenInput.value);
    } else {
      // No value selected, so focus the first visible row by default
      if (state.visibleRows.length > 0) {
        state.focusedRowIndex = 0;
        const firstRow = state.visibleRows[0];
        firstRow.classList.add("bg-light");
        this.scrollToRow(firstRow, state.scrollContainer);
      }
    }

    // Create and insert search input
    this.createSearchInput(menu, state);

    // Focus the search input
    setTimeout(() => {
      const searchInput = menu.querySelector("[data-dropdown-search]");
      if (searchInput) {
        searchInput.focus();
      }
    }, 20);
  }

  closeDropdown(menu, state) {
    menu.classList.add("d-none");
    state.isOpen = false;

    // Clear search input when closing
    const searchInput = menu.querySelector("[data-dropdown-search]");
    if (searchInput) {
      searchInput.value = "";
    }
  }

  createSearchInput(menu, state) {
    // Check if search input already exists
    let searchInput = menu.querySelector("[data-dropdown-search]");
    if (searchInput) return;

    // Create search input container
    const searchContainer = document.createElement("div");
    searchContainer.className = "p-2 border_b";

    // Create search input
    searchInput = document.createElement("input");
    searchInput.setAttribute("data-dropdown-search", "");
    searchInput.type = "text";
    searchInput.placeholder = "Search...";
    searchInput.className = "w-full form-control";

    searchContainer.appendChild(searchInput);
    menu.insertBefore(searchContainer, menu.firstChild);

    this.setupSearchInputListeners(searchInput, menu, state);
  }

  setupSearchInputListeners(searchInput, menu, state) {
    searchInput.addEventListener("keydown", (event) => {
      if (event.key === "Tab") {
        // Allow normal tab behavior
      } else if (event.key === "Escape") {
        const dropdownId = menu.getAttribute("data-dropdown-id");
        const button = document.querySelector(`[data-dropdown-button][data-dropdown-id="${dropdownId}"]`);
        this.closeDropdown(menu, button._dropdownState);
        if (button) {
          button.focus();
        }
      } else if (event.key === "ArrowDown") {
        event.preventDefault();
        this.navigateToRow(1, state);
      } else if (event.key === "ArrowUp") {
        event.preventDefault();
        this.navigateToRow(-1, state);
      } else if (event.key === "Enter") {
        event.preventDefault();
        // MODIFIED: Auto-select first visible row if none is focused
        if (state.focusedRowIndex === -1 && state.visibleRows.length > 0) {
          state.focusedRowIndex = 0;
          const firstVisibleRow = state.visibleRows[0];
          firstVisibleRow.classList.add("bg-light");
        }
        this.selectFocusedRow(state);
      }
    });

    // Search functionality
    searchInput.addEventListener("input", (event) => {
      const query = event.target.value.toLowerCase().trim();
      this.filterRows(query, state);
      state.focusedRowIndex = -1; // Reset focus when filtering
      this.clearRowFocus(state.allRows);
    });
  }

  filterRows(query, state) {
    if (!state.tableBody || !state.allRows.length) {
      return;
    }

    state.visibleRows = [];

    // Filter all rows
    state.allRows.forEach((row) => {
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

  navigateToRow(direction, state) {
    if (state.visibleRows.length === 0) return;

    this.clearRowFocus(state.allRows);

    let newIndex = state.focusedRowIndex + direction;

    // Wrap around
    if (newIndex >= state.visibleRows.length) {
      newIndex = 0;
    } else if (newIndex < 0) {
      newIndex = state.visibleRows.length - 1;
    }

    state.focusedRowIndex = newIndex;
    const focusedRow = state.visibleRows[newIndex];

    focusedRow.classList.add("bg-light");

    this.scrollToRow(focusedRow, state.scrollContainer);
  }

  scrollToRow(row, scrollContainer) {
    if (!scrollContainer) return;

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

  selectFocusedRow(state) {
    if (state.focusedRowIndex >= 0 && state.focusedRowIndex < state.visibleRows.length) {
      const focusedRow = state.visibleRows[state.focusedRowIndex];
      this.selectRow(focusedRow, state);
    }
  }

  selectRow(row, state) {
    const dataId = row.getAttribute("data-id");
    if (!dataId) {
      return;
    }

    // Set hidden input to selected data-id
    if (state.hiddenInput) {
      const inputValue = dataId === "0" ? "" : dataId;
      state.hiddenInput.value = inputValue;
      state.hiddenInput.removeAttribute("value");
      state.hiddenInput.setAttribute("value", inputValue);
    }

    // Update display text
    this.updateDisplayText(row, state);

    // Update clear button visibility
    this.updateClearButtonVisibility(state);

    // Close dropdown
    const menu = document.querySelector(`[data-dropdown-menu][data-dropdown-id="${state.dropdownId}"]`);
    const button = document.querySelector(`[data-dropdown-button][data-dropdown-id="${state.dropdownId}"]`);

    if (menu) {
      this.closeDropdown(menu, state);
    }

    // Return focus to button
    if (button) {
      button.focus();
    }
  }

  updateDisplayText(selectedRow, state) {
    const button = document.querySelector(`[data-dropdown-button][data-dropdown-id="${state.dropdownId}"]`);
    if (!button) {
      return;
    }

    const displayColumns = button.getAttribute("data-display-columns");
    const textElement = button.querySelector("[data-dropdown-text]");

    if (!textElement) {
      return;
    }

    // Check if this is data-id="0", show "Select"
    const dataId = selectedRow.getAttribute("data-id");
    if (dataId === "0") {
      textElement.textContent = "Select";
      return;
    }

    if (!displayColumns) {
      return;
    }

    // Parse display columns and get text from specified columns
    const columnIndices = displayColumns.split(",").map((index) => parseInt(index.trim()));
    const cells = selectedRow.querySelectorAll("td");

    const displayTexts = columnIndices
      .map((index) => {
        if (index >= 0 && index < cells.length) {
          return cells[index].textContent.trim();
        }
        return "";
      })
      .filter((text) => text !== "");

    const displayText = displayTexts.join(" - ");
    textElement.textContent = displayText || "Select";
  }

  clearRowFocus(allRows) {
    allRows.forEach((row) => {
      row.classList.remove("bg-light");
    });
  }

  setupRowClickHandlers(state) {
    if (!state.allRows) return;

    // Setup click handlers for all rows
    state.allRows.forEach((row) => {
      row.addEventListener("click", (event) => {
        event.preventDefault();
        this.selectRow(row, state);
      });
    });
  }

  initializeFromHiddenInput(state) {
    if (!state.hiddenInput || !state.hiddenInput.value) {
      // If no hidden input value, ensure display shows "Select"
      const button = document.querySelector(`[data-dropdown-button][data-dropdown-id="${state.dropdownId}"]`);
      if (button) {
        const textElement = button.querySelector("[data-dropdown-text]");
        if (textElement) {
          textElement.textContent = "Select";
        }
      }
      return;
    }

    const existingValue = state.hiddenInput.value.trim();
    if (!existingValue || existingValue === "0") {
      const button = document.querySelector(`[data-dropdown-button][data-dropdown-id="${state.dropdownId}"]`);
      if (button) {
        const textElement = button.querySelector("[data-dropdown-text]");
        if (textElement) {
          textElement.textContent = "Select";
        }
      }
      return;
    }

    const matchingRow = state.allRows.find((row) => row.getAttribute("data-id") === existingValue);

    if (matchingRow) {
      this.updateDisplayText(matchingRow, state);
    }
  }

  // Cleanup method
  destroy() {
    this.hiddenInputObservers.forEach(({ observer, intervalId }) => {
      observer.disconnect();
      clearInterval(intervalId);
    });
    this.hiddenInputObservers.clear();
    this.initializedDropdowns.clear();
  }
}

// Initialize on DOMContentLoaded
document.addEventListener("DOMContentLoaded", () => {
  new SimpleDropdown();

  // Auto Form Submit on Dropdown Value Change
  const targetElements = document.querySelectorAll("[data-hidden-input][data-dropdown-id].OnChangeValueSubmitClosestForm");

  targetElements.forEach(function (element) {
    const form = element.closest("form");

    if (!form) {
      console.warn("No form found for element:", element);
      return;
    }

    let lastValue = element.value || "";

    const actionInput = form.querySelector('input[name="action"], #FormActionInput');
    if (actionInput) {
      form.querySelectorAll('button[name="action"], button[type="submit"]').forEach((btn) => {
        btn.addEventListener("click", () => {
          actionInput.value = "";
        });
      });
    }

    setInterval(() => {
      const currentValue = element.value || "";

      if (currentValue !== lastValue) {
        lastValue = currentValue;

        if (actionInput) {
          const dropdownId = element.getAttribute("data-dropdown-id");
          actionInput.value = dropdownId ? dropdownId + "Change" : "DropdownChange";
        }

        console.log("Submitting form for element:", element.id || element.name);
        form.submit();
      }
    }, 100);
  });

  const observer = new MutationObserver(function (mutations) {
    let foundNewElements = false;

    mutations.forEach(function (mutation) {
      if (mutation.addedNodes.length > 0) {
        for (const node of mutation.addedNodes) {
          if (node.nodeType === 1) {
            if (node.matches && (node.matches("[data-hidden-input][data-dropdown-id].OnChangeValueSubmitClosestForm") || node.querySelector("[data-hidden-input][data-dropdown-id].OnChangeValueSubmitClosestForm"))) {
              foundNewElements = true;
              break;
            }
          }
        }
      }
    });

    if (foundNewElements) {
      setTimeout(function () {
        const newElements = document.querySelectorAll("[data-hidden-input][data-dropdown-id].OnChangeValueSubmitClosestForm:not([data-auto-submit-setup])");

        newElements.forEach(function (element) {
          element.setAttribute("data-auto-submit-setup", "true");

          const form = element.closest("form");
          if (!form) return;

          let lastValue = element.value || "";

          const actionInput = form.querySelector('input[name="action"], #FormActionInput');
          if (actionInput) {
            form.querySelectorAll('button[name="action"], button[type="submit"]').forEach((btn) => {
              btn.addEventListener("click", () => {
                actionInput.value = "";
              });
            });
          }

          setInterval(() => {
            const currentValue = element.value || "";

            if (currentValue !== lastValue) {
              lastValue = currentValue;

              if (actionInput) {
                const dropdownId = element.getAttribute("data-dropdown-id");
                actionInput.value = dropdownId ? dropdownId + "Change" : "DropdownChange";
              }

              form.submit();
            }
          }, 100);
        });
      }, 100);
    }
  });

  targetElements.forEach(function (element) {
    element.setAttribute("data-auto-submit-setup", "true");
  });

  observer.observe(document.body, {
    childList: true,
    subtree: true,
  });
});

// Global utility function
window.setupAutoSubmitDropdowns = function () {
  const event = new CustomEvent("setupAutoSubmit");
  document.dispatchEvent(event);
};

{
  /* <div class="relative w-full">
  <span tabindex="0" data-dropdown-button data-dropdown-id="ABCSelection" data-display-columns="0,1,2" data-value-column="" class="form-input w-full flex justify-between items-center cursor-pointer focus:outline-none focus:ring-2 focus:ring-c11">
    <span data-dropdown-text>Select</span>
    <div>
      <i data-dropdown-clear class="ri-close-circle-line text-xl input-error-text cursor-pointer hidden"></i>
      <i class="ri-arrow-down-s-line text-xl text-gray-500"></i>
    </div>
  </span>
  <input tabindex="-1" readonly data-hidden-input data-dropdown-id="ABCSelection" class="OnChangeValueSubmitClosestForm data-hidden-input-Enter1 form-input absolute top-0 right-0 opacity-0 pointer-events-none" />
  <div data-dropdown-menu data-dropdown-id="ABCSelection" class="absolute top-full left-0 z-50 border_4 bg-white dark:bg-neutral-800 w-full mt-2 shadow-lg rounded-[2px] hidden">
    <div class="max-h-60 overflow-y-auto">
      <table class="w-full text-[13px] text-left">
        <thead class="bg-gray-300 dark:bg-neutral-900 sticky top-0">
          <tr>
            <th class="px-2 py-1 border_4">data col1</th>
            <th class="px-2 py-1 border_4">data col2</th>
          </tr>
        </thead>
        <tbody data-dropdown-list>
          <tr class="cursor-pointer hover:bg-gray-100 dark:hover:bg-neutral-700" data-id="51">
            <td class="px-3 py-2 border_4">data1-1</td>
            <td class="px-3 py-2 border_4">data1-2</td>
          </tr>
          <tr class="cursor-pointer hover:bg-gray-100 dark:hover:bg-neutral-700" data-id="85X2">
            <td class="px-3 py-2 border_4">data2-1</td>
            <td class="px-3 py-2 border_4">data2-2</td>
          </tr>
          <tr class="cursor-pointer hover:bg-gray-100 dark:hover:bg-neutral-700" data-id="5">
            <td class="px-3 py-2 border_4">data3-1</td>
            <td class="px-3 py-2 border_4">data3-2</td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</div>; */
}
