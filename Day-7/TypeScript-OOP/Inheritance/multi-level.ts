class Demo {
    title1: string = "Hello";
    demomethod(): void {
        console.log("Demo class");
}
}
class Test extends Demo {
    testmethod(): void {
        console.log("test extends");
    }
}
class project1 extends Test {
    projectproperties(): void {
        this.testmethod();
        this.demomethod();
        console.log(this.title1);
        console.log("parent");
    }
}
let t1:project1=new project1();
t1.projectproperties();
