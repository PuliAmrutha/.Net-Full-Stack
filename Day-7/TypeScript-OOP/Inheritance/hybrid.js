"use strict";
class ProjectImplementation {
    name;
    salary;
    id;
    constructor(name, salary, id) {
        this.name = name;
        this.salary = salary;
        this.id = id;
    }
    displayDetails() {
        console.log(this.name, this.salary, this.id);
    }
    calculateSalary(months) {
        return months * this.salary;
    }
    reviewCode() {
        console.log("review code Here");
    }
    designingSystem() {
        console.log("designing system");
    }
    writeCode() {
        console.log("write");
    }
    debugCode() {
        console.log("debugg");
    }
    manualTesting() {
        console.log("manual");
    }
    findBugs() {
        console.log("find");
    }
    writeTest() {
        console.log("write");
    }
    executeScript() {
        console.log("execute");
    }
    assigntasks() {
        this.writeCode();
        this.debugCode();
    }
    monitorProject() {
        this.reviewCode();
        this.designingSystem();
    }
    generateReport() {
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
