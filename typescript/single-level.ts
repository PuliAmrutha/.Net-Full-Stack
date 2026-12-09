class Demo1{
    displayed():void{
        console.log("this is superclasss");
        
    }
}
class Test2 extends Demo1{
    testing():void{
        console.log("this is subclass");
    }
}
let t2:Test2=new Test2;
t2.testing();
t2.displayed();
