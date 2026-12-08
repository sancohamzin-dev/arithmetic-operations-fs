module ArithmeticOperations

let add (a: float) (b: float) =
    a + b

let subtract (a: float) (b: float) =
    a - b

let multiply (a: float) (b: float) =
    a * b

let divide (a: float) (b: float) : Result<float, string> =
    if b = 0.0 then
        Error "Cannot divide by zero."
    else
        Ok (a / b)
