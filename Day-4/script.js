// JavaScript Introduction & Tokens

// 1. Identifiers
let studentName = "Amrutha";
let age = 20;

// 2. Keywords
let course = "JavaScript";
const college = "Gudlavalleru Engineering College";

// 3. Literals
let name = "Amrutha"; // String literal
let marks = 95; // Number literal
let isPassed = true; // Boolean literal
let value = null; // Null literal

// 4. Operators
let a = 10;
let b = 5;

let sum = a + b;
let difference = a - b;
let multiplication = a * b;
let division = a / b;

// 5. Separators
let student = {
  name: "Amrutha",
  age: 20,
};

let subjects = ["HTML", "CSS", "JavaScript"];

// 6. Comments
// This is a single-line comment

/*
 This is a
 multi-line comment
*/

// Display outputs
console.log("Student Name:", studentName);
console.log("Age:", age);
console.log("Course:", course);
console.log("College:", college);

console.log("String Literal:", name);
console.log("Number Literal:", marks);
console.log("Boolean Literal:", isPassed);
console.log("Null Literal:", value);

console.log("Addition:", sum);
console.log("Subtraction:", difference);
console.log("Multiplication:", multiplication);
console.log("Division:", division);

console.log("Student Details:", student);
console.log("Subjects:", subjects);
//------------Variable Declaration and Initiliazation and redeclaration and reinitialiation 
let Productname = "Bottle";
Productname = "Plank";
console.log(Productname);
let price;
price=100;
console.log(price);

var productDeliverry;
productDeliverry="sunday";
console.log(productDeliverry);

var productDeliverry="tomarrow";
console.log(productDeliverry);

const ProductStatus="Accepted";
console.log(ProductStatus);
//----------------------Hoisting-------------
//hoisting using var
//console.log(Customer);//undefined
var Customer="User"
//hoisting using let
//console.log(CustomerName);//Reference Error
let CustomerName="AmruthaReddy";
//hoisting using const
//console.log(CustomerId);//Reference Error
const CustomerId=101;
//----------DataTYpe----------------
let CollegeName="SRGEC";
let CollegeNo=987654321;
let isActive=true;
let undefinedval=undefined;
let nullVal=null;
let Mysalary=900007862756113n;
let a1=Symbol("Puli");
let a2=Symbol("Tiger");
let stuDetails={
    "myname":"Ammuuu",
    myRoll:"2312I9",
}
console.log(typeof CollegeName);
console.log(typeof CollegeNo);
console.log(typeof isActive);
console.log(typeof undefinedval);
console.log(typeof nullVal);
console.log(typeof Mysalary);
console.log(a1!=a2);
console.log( typeof stuDetails);
//------------Arrays------------------
let arr1=["Amrutha","pavani","Sravanthi","Anjum","Deepu","Hema","Nicy","Meghana","Bhagya","Subbu"];
arr1.push("Neha");
console.log(arr1);
arr1.pop();
console.log(arr1);
arr1.shift()
console.log(arr1);
arr1.unshift("PuliReddy");
console.log(arr1);
console.log(arr1.slice(0,2));
arr1.splice(1,"Januu","deepika");
console.log(arr1);
arr1.indexOf(5);
console.log(arr1);
arr1.includes("Amrutha");
console.log(arr1);
let arr2=["jam","mango"]
arr2.join("")
console.log(arr2);
arr1.concat(age);
console.log(arr1);
arr1.reverse()
console.log(arr1);
arr1.sort()
console.log(arr1);
//----------ForEach----------
let arr3=[]
arr1.forEach(element => {
    arr3.push(element);    
});
console.log(arr3);
//---------------Map------------
let PricesSold=[100,200,300,400,500,600]
let discoutPricesSold=PricesSold.map((x)=>{
    return x-x/10;
})
console.log(discoutPricesSold);

let range=discoutPricesSold.filter((cost)=>{
    return cost >= 200 && cost <= 500;
})
console.log(range);

let total=range.reduce((sum,acc=0)=>{
    return sum+acc;
})
console.log(total);

//-------------find-------------------
let numbers = [10, 20, 30, 40, 50];

let result = numbers.find((num) => {
    return num > 25;
});

console.log(result);


















