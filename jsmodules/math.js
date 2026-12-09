
// Named Exports

export let a = 10;
export let b = 20;

export function add() {
    console.log("Addition:", a + b);
}

export function sub() {
    console.log("Subtraction:", a - b);
}

export function mul() {
    console.log("Multiplication:", a * b);
}

// Default Export

export default function greet() {
    console.log("Welcome to JavaScript Modules!");
}
