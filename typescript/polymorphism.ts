class Amazon {
    order(): void {
        console.log("welcome to amazon");
    }
}
class cloths extends Amazon {
    order(): void {
        console.log("ordering cloths");
    }
}
class Grocessary extends Amazon {
    order(): void {
        console.log("ordering grocessary");
    }
}
class FootWear extends Amazon {
    order(): void {
        console.log("ordering footwear !!!");
    }
}
class User{
     static buy(a1:Amazon){
        a1.order();
    }
}
console.log(new FootWear);
