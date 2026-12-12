interface Employee {
    name: string;
    salary: number;
    id: string;
    displayDetails(): void;
    calculateSalary(months: number): number;
}
interface Developer extends Employee {
    writeCode(): void;
    debugCode(): void;
}
interface Test extends Employee {
    manualTesting(): void;
    findBugs(): void;
}
interface seniorDeveloper extends Developer {
    reviewCode(): void;
    designingSystem(): void;
}
interface AutomationTester extends Test {
    writeTest(): void;
    executeScript(): void;
}
class ProjectImplementation implements seniorDeveloper, AutomationTester {
    name: string;
    salary: number;
    id: string;
    constructor(name: string, salary: number, id: string) {
        this.name = name;
        this.salary = salary;
        this.id = id;
    }
    displayDetails(): void {
        console.log(this.name, this.salary, this.id);
    }

    calculateSalary(months: number): number {
        return months * this.salary
    }
    reviewCode(): void {
        console.log("review code Here");
    }
    designingSystem(): void {
        console.log("designing system");
    }
    writeCode(): void {
        console.log("write");
    }
    debugCode(): void {
        console.log("debugg");

    }
    manualTesting(): void {
        console.log("manual");

    }
    findBugs(): void {
        console.log("find");

    }
    writeTest(): void {
        console.log("write");

    }
    executeScript(): void {
        console.log("execute");

    }
    assigntasks(): void {
        this.writeCode();
        this.debugCode();
    }
    monitorProject(): void {
        this.reviewCode();
        this.designingSystem();
    }
    generateReport(): void {
        this.manualTesting();
        this.findBugs();
        this.writeTest();
        this.executeScript();

    }
}
let project = new ProjectImplementation("Amrutha", 560000, "2348I9");

project.displayDetails();
console.log(project.calculateSalary(9));
project.assigntasks();
project.monitorProject();
project.writeCode();
project.generateReport();