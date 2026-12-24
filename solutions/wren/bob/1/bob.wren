class Bob {
  static hey(message) {
    var reply = "Fine. Be that way!"
    message = message.trim()

    if (message.isEmpty) {
      return reply
    }
    
    if (message[-1] == "?") {
      reply = "Sure."
      
      for (c in message) {
        if ("ABCDEFGHIJKLMNOPQRSTUVWXYZ".contains(c)) {
          reply = "Calm down, I know what I'm doing!"
          break
        }
      }
      
      for (c in message) {
        if ("abcdefghijklmnopqrstuvwxyz".contains(c)) {
          reply = "Sure."
          break
        }
      }
    } else {
      reply = "Whatever."
      for (c in message) {
        if ("ABCDEFGHIJKLMNOPQRSTUVWXYZ".contains(c)) {
          reply = "Whoa, chill out!"
          break
        }
      }

      for (c in message) {
        if ("abcdefghijklmnopqrstuvwxyz".contains(c)) {
          reply = "Whatever."
          break
        }
      }
    }

    return reply
  }
}
