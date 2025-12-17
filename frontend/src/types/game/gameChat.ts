import {GameChatMessage} from "./gameChatMessage.ts";

export interface GameChat {
    generalMessages: GameChatMessage[]
    spyMessages: GameChatMessage[]
}