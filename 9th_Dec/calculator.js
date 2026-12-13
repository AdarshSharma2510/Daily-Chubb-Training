const display = document.querySelector("#display");
const expression = document.querySelector("#expression");
const keypad = document.querySelector(".keypad");

let currentValue = "0";
let storedValue = null;
let pendingOperator = null;
let shouldResetDisplay = false;
let justEvaluated = false;

const operatorFunctions = {
  "+": (left, right) => left + right,
  "−": (left, right) => left - right,
  "×": (left, right) => left * right,
  "÷": (left, right) => left / right,
};

function formatNumber(number) {
  if (!Number.isFinite(number)) {
    return "Error";
  }

  const rounded = Number.parseFloat(number.toPrecision(11));
  return String(Object.is(rounded, -0) ? 0 : rounded);
}

function render() {
  display.textContent = currentValue;
  expression.textContent = pendingOperator
    ? `${formatNumber(storedValue)} ${pendingOperator}`
    : "";

  keypad.querySelectorAll('[data-action="operator"]').forEach((button) => {
    button.classList.toggle(
      "is-selected",
      button.dataset.value === pendingOperator && shouldResetDisplay,
    );
  });

  const isFresh = currentValue === "0" && !pendingOperator && !expression.textContent;
  keypad.querySelector('[data-action="clear"]').textContent = isFresh ? "AC" : "C";
}

function clear() {
  currentValue = "0";
  storedValue = null;
  pendingOperator = null;
  shouldResetDisplay = false;
  justEvaluated = false;
  render();
}

function clearEntry() {
  currentValue = "0";
  shouldResetDisplay = false;
  justEvaluated = false;
  render();
}

function enterDigit(digit) {
  if (currentValue === "Error" || shouldResetDisplay || justEvaluated) {
    currentValue = digit;
    shouldResetDisplay = false;
    justEvaluated = false;
  } else if (currentValue === "0") {
    currentValue = digit;
  } else if (currentValue.length < 15) {
    currentValue += digit;
  }
  render();
}

function enterDecimal() {
  if (currentValue === "Error" || shouldResetDisplay || justEvaluated) {
    currentValue = "0.";
    shouldResetDisplay = false;
    justEvaluated = false;
  } else if (!currentValue.includes(".")) {
    currentValue += ".";
  }
  render();
}

function setOperator(operator) {
  if (currentValue === "Error") {
    clear();
    return;
  }

  const input = Number(currentValue);
  if (pendingOperator && !shouldResetDisplay) {
    const result = operatorFunctions[pendingOperator](storedValue, input);
    currentValue = formatNumber(result);
    if (currentValue === "Error") {
      storedValue = null;
      pendingOperator = null;
      shouldResetDisplay = false;
      justEvaluated = false;
      render();
      return;
    }
    storedValue = Number(currentValue);
  } else if (storedValue === null || justEvaluated) {
    storedValue = input;
  }

  pendingOperator = operator;
  shouldResetDisplay = true;
  justEvaluated = false;
  render();
}

function calculate() {
  if (!pendingOperator || storedValue === null || currentValue === "Error") {
    return;
  }

  const operator = pendingOperator;
  const left = storedValue;
  const right = Number(currentValue);
  currentValue = formatNumber(operatorFunctions[operator](left, right));
  expression.textContent = `${formatNumber(left)} ${operator} ${formatNumber(right)} =`;
  storedValue = null;
  pendingOperator = null;
  shouldResetDisplay = false;
  justEvaluated = true;
  render();
  expression.textContent = `${formatNumber(left)} ${operator} ${formatNumber(right)} =`;
}

function applyAction(action, value) {
  if (action === "digit") {
    enterDigit(value);
  } else if (action === "decimal") {
    enterDecimal();
  } else if (action === "operator") {
    setOperator(value);
  } else if (action === "equals") {
    calculate();
  } else if (action === "clear") {
    if (currentValue === "0" && !pendingOperator || currentValue === "Error") {
      clear();
    } else {
      clearEntry();
    }
  } else if (action === "sign" && currentValue !== "Error") {
    currentValue = formatNumber(-Number(currentValue));
    render();
  } else if (action === "percent" && currentValue !== "Error") {
    currentValue = formatNumber(Number(currentValue) / 100);
    render();
  } else if (action === "backspace" && currentValue !== "Error") {
    currentValue = currentValue.length > 1 ? currentValue.slice(0, -1) : "0";
    if (currentValue === "-") {
      currentValue = "0";
    }
    render();
  }
}

keypad.addEventListener("click", (event) => {
  const button = event.target.closest("button");
  if (!button) {
    return;
  }

  applyAction(button.dataset.action, button.dataset.value);
});

document.addEventListener("keydown", (event) => {
  if (/^\d$/.test(event.key)) {
    applyAction("digit", event.key);
  } else if (event.key === "." || event.key === ",") {
    applyAction("decimal");
  } else if (event.key === "+") {
    applyAction("operator", "+");
  } else if (event.key === "-") {
    applyAction("operator", "−");
  } else if (event.key === "*") {
    applyAction("operator", "×");
  } else if (event.key === "/") {
    applyAction("operator", "÷");
  } else if (event.key === "Enter" || event.key === "=") {
    applyAction("equals");
  } else if (event.key === "Backspace") {
    applyAction("backspace");
  } else if (event.key === "Escape") {
    applyAction("clear");
  } else if (event.key === "%") {
    applyAction("percent");
  } else {
    return;
  }

  event.preventDefault();
});

render();
