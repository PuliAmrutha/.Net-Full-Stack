"use strict";
class Demo1 {
    displayed() {
        console.log("this is superclasss");
    }
}
class Test2 extends Demo1 {
    testing() {
        console.log("this is subclass");
    }
}
let t2 = new Test2;
t2.testing();
t2.displayed();
