abstract class Person {
    name?: string;
    age?: number;
    email?: string;
}
class Student extends Person {
    constructor(name: string, age: number, email: string) {
        super();
        this.name = name;
        this.age = age;
        this.email = email;
    }
    displayDetails(): void {
        console.log("Name : ", this.name);
        console.log("Email : ", this.email);
        console.log("Age : ", this.age);
    }
    study(): void {
        console.log(`${this.name} studied Well...`);
    }
    writeExam() {
        console.log(`${this.name} done there Exam...`);
    }
}
class Staff extends Person {
    constructor(name: string, age: number, email: string) {
        super();
        this.name = name;
        this.age = age;
        this.email = email;
    }
    displayDetails(): void {
        console.log("Name : ", this.name);
        console.log("Email : ", this.email);
        console.log("Age : ", this.age);
    }
    teach(): void {
        console.log(`${this.name} teaches Very well`);
    }
    evaluate(): void {
        console.log(`${this.age} is evaluated to pass as a teacher`);
    }

}

let teacher1 = new Staff("Amrutha", 20, "puli@gmail.com");
teacher1.displayDetails()
teacher1.teach()
teacher1.evaluate()
class principle extends Person {
    constructor(name: string, age: number) {
        super();
        this.age = age
        this.name = name
    }
    displayDetails(): void {
        console.log(` I am ${this.name} `);
        console.log(`My age:${this.age}`);
    }
    manageCollege(): void {
        console.log(` my name is ${this.name} and i am managing very well of my college`);
    }
}
let principalobj = new principle("Siva", 15);
principalobj.displayDetails()
principalobj.manageCollege()
let std1 = new Student("sai", 25, "sai@gmail.com");
std1.displayDetails()
std1.study()
std1.writeExam()


let std2 = new Student("rani", 22, "rani@gmail.com")
std2.displayDetails();
std2.study();
std2.writeExam()