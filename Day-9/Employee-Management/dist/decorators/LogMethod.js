export function LogMethod(target, propertyKey, descriptor) {
    const originalMethod = descriptor.value;
    descriptor.value = function (...args) {
        console.log(`Method ${propertyKey} is called`);
        return originalMethod.apply(this, args);
    };
    return descriptor;
}
//# sourceMappingURL=LogMethod.js.map