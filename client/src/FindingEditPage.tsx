import {Finding, UserLink, type UserModel} from "./generated-client.ts";
import {useParams} from "react-router-dom";
import {useEffect, useState} from "react";
import {authClient, findingClient} from "./api.ts";
import {useAtom} from "jotai";
import {userAtom} from "./atoms.ts";
export default function FindingEditPage(){
    
    let {id} = useParams();
    
    const [finding, setFinding] = useState<Finding>();
    const [loadFailed, setLoadFailed] = useState<boolean>(false)
    const [, setUser] = useState<UserModel | null>(null)
    const [noAccess, setNoAccess] = useState<boolean>(false)



    useEffect(() => {

        authClient.getUserInfo()
            .then(result => {
                setUser(result);
                if(!result?.isAuthenticated){
                    setNoAccess(true)
                }
            })
            .catch(() => {
                setNoAccess(true)
            })
        
        if(!noAccess){
            console.log("ID: " + id);
            findingClient.getFindingWithId(id!).then(result => {
                setFinding(result);
            }).catch((err ) => {
                console.log(err.message)
                setLoadFailed(true);
            })
        }
    },[])

    function userListToString(users: UserLink[]){
        let finalString = ""
        let count = 0

        users.map(u => {
            count++;

            if (users.length == count){ //if this is the last one
                finalString += (u.displayName != null && u.displayName != "" ? u.displayName : u.email) ;
            } else {
                finalString += (u.displayName != null && u.displayName != "" ? u.displayName : u.email) + ", ";
            }
        })
        return finalString
    }

    if (noAccess) return <p role="alert">You dont have access to this finding.</p>

    if (loadFailed) return <p role="alert">Could not load finding.</p>
    
    return <div>
        {finding != null ? <div>
            <p>{finding!.findingId}</p>
            
            <p>test</p>

            <p>{finding!.users != null && finding!.users.length > 0 ? userListToString(finding!.users) : "" }</p>

        </div> : <>not loaded yet</>}
        
        

    </div>
    
}