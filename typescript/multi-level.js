"use strict";
class Demo {
    title1 = "Hello";
    demomethod() {
        console.log("Demo class");
    }
}
class Test extends Demo {
    testmethod() {
        console.log("test extends");
    }
}
class project1 extends Test {
    projectproperties() {
        this.testmethod();
        this.demomethod();
        console.log(this.title1);
        console.log("parent");
    }
}
let t1 = new project1();
t1.projectproperties();
