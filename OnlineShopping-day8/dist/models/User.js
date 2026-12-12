export class User {
    userId;
    name;
    email;
    constructor(userId, name, email) {
        this.userId = userId;
        this.name = name;
        this.email = email;
    }
    login() {
        console.log(`${this.name} logged in successfully`);
    }
}
//# sourceMappingURL=User.js.map