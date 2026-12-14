import {useEffect, useState} from "react";
import type {Finding, UserLink} from "./generated-client.ts";
import {findingClient} from "./api.ts";
import {useNavigate} from "react-router-dom";

type SortKey = 'title' | 'details' | 'affectedAsset' | 'severity' | 'status' | 'users' | 'creator'

export default function FindingTablePage(){
    
    const [allFindings, setAllFindings] = useState<Finding[]>([])
    const [ascending, setAscending] = useState(true)
    const [loadFailed, setLoadFailed] = useState(false)
    
    //const [allUsers, setAllUsers] = useState<UserLink[] | null>(null)

    const navigate = useNavigate();


    useEffect(() => {
        findingClient.getAllFindings().then(result => {
            setAllFindings(result)
        }).catch(() => {
            setLoadFailed(true)
        })

        /*userLinkClient.getAllUserLinks().then((result) => {
            setAllUsers(result)
            console.log(result)
        }).catch((err ) => {
            console.log(err.message)
        })*/
    }, [])
    
    function sort(key: SortKey) {
        setAllFindings(findings => [...findings].sort((a, b) => {
            const left = a[key] ?? ''
            const right = b[key] ?? ''
            const direction = ascending ? 1 : -1
            if (left < right) return -direction
            if (left > right) return direction
            return 0
        }))
        setAscending(!ascending)
    }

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

    if (loadFailed) return <p role="alert">Could not load findings.</p>

    return <>
        {allFindings?.length > 0 && (
            <div className="user-roles-table">
            <table>
                <thead>
                    <tr>
                        <th key={"title"} scope="col">Title <button onClick={() => sort("title")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"details"} scope="col">Details <button onClick={() => sort("details")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"affectedAsset"} scope="col">Affected Asset <button onClick={() => sort("affectedAsset")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"severity"} scope="col">Severity <button onClick={() => sort("severity")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"status"} scope="col">Status <button onClick={() => sort("status")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"creator"} scope="col">Creator <button onClick={() => sort("creator")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"assignedUser"} scope="col">Assigned User(s) <button onClick={() => sort("users")}>{ascending ? "▲" : "▼"}</button></th>
                        <th key={"edit"} scope="col">Edit</th>


                    </tr>
                </thead>
                <tbody>
                    {allFindings.map(f  => {
                        
                        return (
                            <tr key={f.findingId}>
                                <td>{f.title}</td>
                                <td>{f.details}</td>
                                <td>{f.affectedAsset}</td>
                                <td>{f.severity}</td>
                                <td>{f.status}</td>
                                <td>{f.creator?.email != null ? f.creator.email : f.reporterEmail + " (external reporter)"}</td>
                                <td>{f.users != null && f.users.length > 0 ? userListToString(f.users) : "" }</td>
                                <td> <button onClick={() => {navigate(`/finding/${f.findingId}`)}}>Edit</button> </td>
                                
                            </tr>
                        )
                    })}
                </tbody>
            </table>
        </div>
        )}
    </>
    
    
}
