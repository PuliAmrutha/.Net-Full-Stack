import { User } from "./User.js";
import type { ProductOperations } from "../interfaces/ProductOperations.js";
export declare class Admin extends User implements ProductOperations {
    displayRole(): void;
    addProduct(): void;
    updateProduct(): void;
    deleteProduct(): void;
}
//# sourceMappingURL=Admin.d.ts.map