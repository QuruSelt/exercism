class BankAccount {
  b { _balance }
  s { _state }
  
  construct new() {
    _state = false
    System.print("I can save money now!")
  }

  open() {
    if (!_state) {
      _state = true
      _balance = 0
      return
    }
    Fiber.abort("Bank account error")
  }

  close() {
    if (_state) {
      _state = false
      return
    }
    Fiber.abort("Bank account error")
  }

  deposit(amount) {
    if (_state && amount >= 0) {
      _balance = _balance + amount
      return
    }
    Fiber.abort("Bank account error")
  }

  withdraw(amount) {
    if (_state && amount >= 0) {
      _balance = _balance - amount
      if (_balance < 0) {
        Fiber.abort("Bank account error")
      }
      return
    }
    Fiber.abort("Bank account error")
  }

  balance {
    if (_state) {
      return _balance
    }
    Fiber.abort("Bank account error")
  }
}
