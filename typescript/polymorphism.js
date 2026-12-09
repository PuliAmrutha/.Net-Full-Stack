"use strict";
class Amazon {
    order() {
        console.log("welcome to amazon");
    }
}
class cloths extends Amazon {
    order() {
        console.log("ordering cloths");
    }
}
class Grocessary extends Amazon {
    order() {
        console.log("ordering grocessary");
    }
}
class FootWear extends Amazon {
    order() {
        console.log("ordering footwear !!!");
    }
}
class User {
    static buy(a1) {
        a1.order();
    }
}
console.log(new FootWear);
